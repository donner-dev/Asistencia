using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_BusinessLayer.Services
{
    public class AsistenciaService : IAsistenciaService
    {
        private readonly IAsistenciaRepository _asistenciaRepository;
        private readonly IAlumnoRepository _alumnoRepository;

        public AsistenciaService(
            IAsistenciaRepository asistenciaRepository,
            IAlumnoRepository alumnoRepository)
        {
            _asistenciaRepository = asistenciaRepository;
            _alumnoRepository = alumnoRepository;
        }

        // ============================================================
        // CAPA 1: Entrada diaria (Preceptor/ADMIN)
        // ============================================================
        public ResultadoServicio<AsistenciaResponseDto> RegistrarEntradaDiaria(
            RegistrarAsistenciaDto dto,
            int usuarioIdQueRegistra)
        {
            // -----------------------------------------------
            // RN-05: Bajas Lógicas (Soft Delete)
            // -----------------------------------------------
            Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);

            if (alumno == null || !alumno.Activo)
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.NoEncontrado,
                    $"El alumno con ID {dto.AlumnoId} no existe o está dado de baja.");
            }

            // -----------------------------------------------
            // RN-01: Anti-duplicados (1 entrada por alumno por día)
            // -----------------------------------------------
            AsistenciaDiaria? existente = _asistenciaRepository
                .ObtenerEntradaPorAlumnoYFecha(dto.AlumnoId, dto.Fecha);

            if (existente != null)
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.Conflicto,
                    $"Ya existe una entrada registrada para el alumno " +
                    $"{alumno.Nombre} {alumno.Apellido} en la fecha {dto.Fecha}.");
            }

            // -----------------------------------------------
            // RN-02: Lógica de la Combi (automática)
            // Si el alumno es de combi y llega tarde, se justifica solo
            // -----------------------------------------------
            var estadoFinal = dto.Estado;
            bool esTardanza = false;
            TimeOnly? horaIngreso = null;

            if (alumno.ModalidadTraslado == ModalidadTraslado.Combi 
                && dto.Estado == EstadoAsistencia.Tardanza)
            {
                estadoFinal = EstadoAsistencia.TardanzaJustificada;
                esTardanza = true;
                horaIngreso = TimeOnly.FromDateTime(DateTime.Now);
            }

            // -----------------------------------------------
            // RN-10: Carga retroactiva exige observación
            // -----------------------------------------------
            bool esCargaRetroactiva = dto.Fecha < DateOnly.FromDateTime(DateTime.Today);

            if (esCargaRetroactiva && string.IsNullOrWhiteSpace(dto.Observacion))
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.Invalido,
                    "La observación es obligatoria para cargas retroactivas " +
                    "(ej: 'Corte de luz, cargado a posteriori').");
            }

            // -----------------------------------------------
            // RN-03: Retiro exige motivo
            // -----------------------------------------------
            if (estadoFinal == EstadoAsistencia.Retirado 
                && string.IsNullOrWhiteSpace(dto.Observacion))
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.Invalido,
                    "El motivo de retiro es obligatorio.");
            }

            // -----------------------------------------------
            // Crear y guardar el registro
            // -----------------------------------------------
            var nuevoRegistro = new AsistenciaDiaria
            {
                AlumnoId = dto.AlumnoId,
                Fecha = dto.Fecha,
                Estado = estadoFinal,
                Observacion = dto.Observacion,
                CargadoPorUsuarioId = usuarioIdQueRegistra,
                CreadoEn = DateTime.Now,
                Tardanza = esTardanza,
                HoraIngreso = horaIngreso,
                HoraRetiro = estadoFinal == EstadoAsistencia.Retirado 
                    ? TimeOnly.FromDateTime(DateTime.Now) : null,
                MotivoRetiro = estadoFinal == EstadoAsistencia.Retirado 
                    ? dto.Observacion : null
            };

            _asistenciaRepository.RegistrarEntrada(nuevoRegistro);
            _asistenciaRepository.Guardar();

            // -----------------------------------------------
            // Respuesta exitosa
            // -----------------------------------------------
            return ResultadoServicio<AsistenciaResponseDto>.Correcto(
                new AsistenciaResponseDto
                {
                    Id = nuevoRegistro.Id,
                    NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
                    EstadoFinal = estadoFinal.ToString(),
                    Mensaje = esCargaRetroactiva
                        ? "Entrada retroactiva registrada con éxito."
                        : "Entrada registrada correctamente."
                });
        }

        // ============================================================
        // CAPA 2: Asistencia en el aula (Docente)
        // ============================================================
        public ResultadoServicio<AsistenciaResponseDto> RegistrarAsistenciaClase(
            RegistrarAsistenciaDto dto,
            int usuarioIdQueRegistra)
        {
            // -----------------------------------------------
            // RN-05: Bajas Lógicas (Soft Delete)
            // -----------------------------------------------
            Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);

            if (alumno == null || !alumno.Activo)
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.NoEncontrado,
                    $"El alumno con ID {dto.AlumnoId} no existe o está dado de baja.");
            }

            // -----------------------------------------------
            // RN-01: Anti-duplicados (validación en código)
            // -----------------------------------------------
            AsistenciaClase? existente = _asistenciaRepository
                .ObtenerClasePorAlumnoMateriaYFecha(
                    dto.AlumnoId, 
                    dto.AsignacionMateriaId, 
                    dto.Fecha);

            if (existente != null)
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.Conflicto,
                    $"Ya existe un registro de asistencia para el alumno " +
                    $"{alumno.Nombre} {alumno.Apellido} en esta materia " +
                    $"para la fecha {dto.Fecha}.");
            }

            // -----------------------------------------------
            // RN-02: Lógica de la Combi (automática)
            // -----------------------------------------------
            var estadoFinal = dto.Estado;

            if (dto.Estado == EstadoAsistencia.Tardanza
                && alumno.ModalidadTraslado == ModalidadTraslado.Combi)
            {
                estadoFinal = EstadoAsistencia.TardanzaJustificada;
            }

            // -----------------------------------------------
            // RN-10: Carga retroactiva exige observación
            // -----------------------------------------------
            bool esCargaRetroactiva = dto.Fecha < DateOnly.FromDateTime(DateTime.Today);

            if (esCargaRetroactiva && string.IsNullOrWhiteSpace(dto.Observacion))
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.Invalido,
                    "La observación es obligatoria para cargas retroactivas.");
            }

            // -----------------------------------------------
            // RN-03: Retiro exige motivo
            // -----------------------------------------------
            if (estadoFinal == EstadoAsistencia.Retirado
                && string.IsNullOrWhiteSpace(dto.Observacion))
            {
                return ResultadoServicio<AsistenciaResponseDto>.Fallido(
                    TipoResultado.Invalido,
                    "El motivo de retiro es obligatorio.");
            }

            // -----------------------------------------------
            // Crear y guardar el registro
            // -----------------------------------------------
            var nuevoRegistro = new AsistenciaClase
            {
                AlumnoId = dto.AlumnoId,
                AsignacionMateriaId = dto.AsignacionMateriaId,
                Fecha = dto.Fecha,
                Estado = estadoFinal,
                Observacion = dto.Observacion,
                CargadoPorUsuarioId = usuarioIdQueRegistra,
                CreadoEn = DateTime.Now
            };

            _asistenciaRepository.RegistrarClase(nuevoRegistro);
            _asistenciaRepository.Guardar();

            // -----------------------------------------------
            // Respuesta exitosa
            // -----------------------------------------------
            return ResultadoServicio<AsistenciaResponseDto>.Correcto(
                new AsistenciaResponseDto
                {
                    Id = nuevoRegistro.Id,
                    NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
                    EstadoFinal = estadoFinal.ToString(),
                    Mensaje = esCargaRetroactiva
                        ? "Asistencia retroactiva registrada con éxito."
                        : "Asistencia registrada correctamente."
                });
        }
    }
}
