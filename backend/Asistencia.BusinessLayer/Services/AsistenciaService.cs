using Microsoft.EntityFrameworkCore;
using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_BusinessLayer.Services;

public sealed class AsistenciaService : IAsistenciaService
{
    private readonly IAsistenciaRepository _asistenciaRepository;
    private readonly IAlumnoRepository _alumnoRepository;
    private readonly IAsignacionMateriaRepository _asignacionRepository;
    private readonly IDocenteRepository _docenteRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRelojService _reloj;

    public AsistenciaService(
        IAsistenciaRepository asistenciaRepository,
        IAlumnoRepository alumnoRepository,
        IAsignacionMateriaRepository asignacionRepository,
        IDocenteRepository docenteRepository,
        IUsuarioRepository usuarioRepository,
        IRelojService reloj)
    {
        _asistenciaRepository = asistenciaRepository;
        _alumnoRepository = alumnoRepository;
        _asignacionRepository = asignacionRepository;
        _docenteRepository = docenteRepository;
        _usuarioRepository = usuarioRepository;
        _reloj = reloj;
    }

    public ResultadoServicio<AsistenciaResponseDto> RegistrarEntrada(
        RegistrarEntradaDto dto,
        int usuarioId)
    {
        DateOnly fecha = NormalizarFecha(dto.Fecha);
        if (fecha < _reloj.HoyArgentina() && string.IsNullOrWhiteSpace(dto.Observacion))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "La carga retroactiva requiere un motivo.");

        Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);
        if (alumno is null || !alumno.Activo)
            return Fallido<AsistenciaResponseDto>(TipoResultado.NoEncontrado, "El alumno no existe o está dado de baja.");

        if (!EsEstadoDiario(dto.Estado))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El estado no es válido para la entrada diaria.");

        if (EsTardanza(dto.Estado) && dto.HoraIngreso is null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "La hora de ingreso es obligatoria para una tardanza.");

        DateTime ahora = _reloj.AhoraUtc();
        AsistenciaDiaria? registro = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(dto.AlumnoId, fecha);
        if (registro is null)
        {
            registro = new AsistenciaDiaria
            {
                AlumnoId = dto.AlumnoId,
                Fecha = fecha,
                CreadoEn = ahora
            };
            _asistenciaRepository.RegistrarEntrada(registro);
        }

        registro.Estado = dto.Estado;
        registro.Observacion = dto.Observacion;
        registro.CargadoPorUsuarioId = usuarioId;
        registro.ModificadoEn = ahora;
        registro.Tardanza = EsTardanza(dto.Estado);
        registro.HoraIngreso = EsTardanza(dto.Estado) ? dto.HoraIngreso : null;

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "La entrada no pudo guardarse por un conflicto concurrente.");
        }

        return ResultadoServicio<AsistenciaResponseDto>.Correcto(Respuesta(registro.Id, alumno, dto.Estado, "Entrada diaria guardada correctamente."));
    }

    public ResultadoServicio<AsistenciaResponseDto> RegistrarRetiro(
        RegistrarRetiroDto dto,
        int usuarioId)
    {
        if (dto.OperacionId is Guid operacionId)
        {
            AsistenciaDiaria? retiroAplicado = _asistenciaRepository.ObtenerEntradaPorSyncUUID(operacionId);
            if (retiroAplicado is not null)
            {
                Alumno? alumnoAplicado = _alumnoRepository.ObtenerPorId(retiroAplicado.AlumnoId);
                if (alumnoAplicado is null)
                    return Fallido<AsistenciaResponseDto>(TipoResultado.NoEncontrado, "El alumno no existe o está dado de baja.");

                return ResultadoServicio<AsistenciaResponseDto>.Correcto(new AsistenciaResponseDto
                {
                    Id = retiroAplicado.Id,
                    NombreAlumno = $"{alumnoAplicado.Nombre} {alumnoAplicado.Apellido}",
                    EstadoFinal = "Retirado",
                    Mensaje = "El retiro ya estaba registrado."
                });
            }
        }

        DateOnly fecha = NormalizarFecha(dto.Fecha);
        Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);
        if (alumno is null || !alumno.Activo)
            return Fallido<AsistenciaResponseDto>(TipoResultado.NoEncontrado, "El alumno no existe o está dado de baja.");

        if (string.IsNullOrWhiteSpace(dto.Motivo))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El motivo de retiro es obligatorio.");

        AsistenciaDiaria? entrada = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(dto.AlumnoId, fecha);
        if (entrada is null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El alumno debe tener una entrada registrada antes de retirarse.");

        string motivo = dto.Motivo.Trim();
        if (entrada.HoraRetiro is not null)
        {
            if (entrada.HoraRetiro == dto.HoraRetiro
                && string.Equals(entrada.MotivoRetiro, motivo, StringComparison.Ordinal))
            {
                return ResultadoServicio<AsistenciaResponseDto>.Correcto(new AsistenciaResponseDto
                {
                    Id = entrada.Id,
                    NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
                    EstadoFinal = "Retirado",
                    Mensaje = "El retiro ya estaba registrado."
                });
            }

            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "El retiro ya fue registrado con otros datos.");
        }

        if (entrada.Estado is not (EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "Solo puede retirarse un alumno que estuvo presente ese día.");

        entrada.HoraRetiro = dto.HoraRetiro;
        entrada.MotivoRetiro = motivo;
        entrada.SyncUUID = dto.OperacionId;
        entrada.ModificadoEn = _reloj.AhoraUtc();

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "El retiro no pudo guardarse por un conflicto concurrente.");
        }

        return ResultadoServicio<AsistenciaResponseDto>.Correcto(new AsistenciaResponseDto
        {
            Id = entrada.Id,
            NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
            EstadoFinal = "Retirado",
            Mensaje = "Retiro registrado correctamente."
        });
    }

    public ResultadoServicio<AsistenciaResponseDto> RegistrarAsistenciaClase(
        RegistrarAsistenciaClaseDto dto,
        int usuarioId)
    {
        DateOnly fecha = NormalizarFecha(dto.Fecha);
        ResultadoServicio<AsignacionMateria> autorizacion = ValidarAsignacion(dto.AsignacionMateriaId, usuarioId);
        if (autorizacion.Tipo != TipoResultado.Ok)
            return Fallido<AsistenciaResponseDto>(autorizacion.Tipo, autorizacion.Mensaje);

        Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);
        if (alumno is null || !alumno.Activo)
            return Fallido<AsistenciaResponseDto>(TipoResultado.NoEncontrado, "El alumno no existe o está dado de baja.");

        if (alumno.Curso != autorizacion.Dato!.Curso)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El alumno no pertenece al curso de la asignación.");

        if (dto.Estado is not (EstadoAsistencia.Presente or EstadoAsistencia.Ausente))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El docente solo puede registrar Presente o Ausente.");

        AsistenciaDiaria? entrada = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(dto.AlumnoId, fecha);
        if (entrada?.HoraRetiro is not null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El alumno fue retirado y no puede modificarse desde el panel docente.");

        EstadoAsistencia estadoClase = entrada?.Estado == EstadoAsistencia.AusenteJustificado
            ? EstadoAsistencia.AusenteJustificado
            : dto.Estado;

        DateTime ahora = _reloj.AhoraUtc();
        AsistenciaClase? registro = _asistenciaRepository.ObtenerClasePorAlumnoMateriaYFecha(
            dto.AlumnoId,
            dto.AsignacionMateriaId,
            fecha);

        if (registro is null)
        {
            registro = new AsistenciaClase
            {
                AlumnoId = dto.AlumnoId,
                AsignacionMateriaId = dto.AsignacionMateriaId,
                Fecha = fecha,
                Estado = estadoClase,
                CreadoEn = ahora
            };
            _asistenciaRepository.RegistrarClase(registro);
        }
        else
        {
            registro.Estado = estadoClase;
        }

        registro.Observacion = dto.Observacion;
        registro.CargadoPorUsuarioId = usuarioId;
        registro.ModificadoEn = ahora;

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "La asistencia de aula no pudo guardarse por un conflicto concurrente.");
        }

        return ResultadoServicio<AsistenciaResponseDto>.Correcto(
            Respuesta(registro.Id, alumno, registro.Estado, "Asistencia de aula registrada correctamente."));
    }

    public ResultadoServicio<PlanillaClaseDto> ObtenerPlanillaClase(int asignacionMateriaId, DateOnly fecha, int usuarioId)
    {
        fecha = NormalizarFecha(fecha);
        ResultadoServicio<AsignacionMateria> autorizacion = ValidarAsignacion(asignacionMateriaId, usuarioId);
        if (autorizacion.Tipo != TipoResultado.Ok)
            return Fallido<PlanillaClaseDto>(autorizacion.Tipo, autorizacion.Mensaje);

        List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(autorizacion.Dato!.Curso);
        List<int> ids = alumnos.Select(a => a.Id).ToList();
        Dictionary<int, AsistenciaDiaria> entradas = _asistenciaRepository
            .ObtenerEntradasPorAlumnosYFecha(ids, fecha)
            .ToDictionary(a => a.AlumnoId);
        List<AsistenciaClase> clasesDelDia = _asistenciaRepository
            .ObtenerClasesPorAsignacionYFecha(asignacionMateriaId, fecha);
        Dictionary<int, AsistenciaClase> clases = clasesDelDia.ToDictionary(a => a.AlumnoId);
        HashSet<(int, string, DateTime, DateTime)> atendidasPorVersion = _asistenciaRepository
            .ObtenerInconsistenciasAtendidas(clasesDelDia.Select(clase => clase.Id))
            .Select(item => (item.AsistenciaClaseId, item.Tipo, item.AsistenciaClaseModificadoEn, item.AsistenciaDiariaModificadoEn))
            .ToHashSet();

        var filas = alumnos
            .Select(alumno => ConstruirFila(
                alumno,
                entradas.GetValueOrDefault(alumno.Id),
                clases.GetValueOrDefault(alumno.Id),
                atendidasPorVersion))
            .OrderBy(f => f.Estado == EstadoAsistencia.Ausente || f.Estado == EstadoAsistencia.AusenteJustificadoRetiro)
            .ThenBy(f => f.AlumnoId)
            .ToList();

        return ResultadoServicio<PlanillaClaseDto>.Correcto(new PlanillaClaseDto
        {
            AsignacionMateriaId = asignacionMateriaId,
            Fecha = fecha,
            Filas = filas
        });
    }

    public ResultadoServicio<PlanillaClaseDto> GuardarPlanillaClase(GuardarPlanillaClaseDto dto, int usuarioId)
    {
        DateOnly fecha = NormalizarFecha(dto.Fecha);
        ResultadoServicio<AsignacionMateria> autorizacion = ValidarAsignacion(dto.AsignacionMateriaId, usuarioId);
        if (autorizacion.Tipo != TipoResultado.Ok)
            return Fallido<PlanillaClaseDto>(autorizacion.Tipo, autorizacion.Mensaje);

        List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(autorizacion.Dato!.Curso);
        Dictionary<int, Alumno> alumnosPorId = alumnos.ToDictionary(a => a.Id);
        Dictionary<int, AsistenciaDiaria> entradas = _asistenciaRepository
            .ObtenerEntradasPorAlumnosYFecha(alumnosPorId.Keys, fecha)
            .ToDictionary(a => a.AlumnoId);
        Dictionary<int, AsistenciaClase> clases = _asistenciaRepository
            .ObtenerClasesPorAsignacionYFecha(dto.AsignacionMateriaId, fecha)
            .ToDictionary(a => a.AlumnoId);
        DateTime ahora = _reloj.AhoraUtc();

        foreach (FilaPlanillaClaseDto fila in dto.Filas)
        {
            if (!alumnosPorId.ContainsKey(fila.AlumnoId))
                return Fallido<PlanillaClaseDto>(TipoResultado.Invalido, "La planilla contiene un alumno que no pertenece al curso.");

            AsistenciaDiaria? entrada = entradas.GetValueOrDefault(fila.AlumnoId);
            bool retirado = entrada?.HoraRetiro is not null;
            EstadoAsistencia estado = retirado
                ? EstadoAsistencia.AusenteJustificadoRetiro
                : entrada?.Estado == EstadoAsistencia.AusenteJustificado
                    ? EstadoAsistencia.AusenteJustificado
                    : fila.Estado;

            if (!retirado
                && entrada?.Estado != EstadoAsistencia.AusenteJustificado
                && estado is not (EstadoAsistencia.Presente or EstadoAsistencia.Ausente))
                return Fallido<PlanillaClaseDto>(TipoResultado.Invalido, "La asistencia de aula solo admite Presente o Ausente.");

            if (retirado)
                fila.Observacion = entrada?.MotivoRetiro;

            if (clases.TryGetValue(fila.AlumnoId, out AsistenciaClase? existente))
            {
                existente.Estado = estado;
                existente.Observacion = fila.Observacion;
                existente.ModificadoEn = ahora;
            }
            else
            {
                clases[fila.AlumnoId] = new AsistenciaClase
                {
                    AlumnoId = fila.AlumnoId,
                    AsignacionMateriaId = dto.AsignacionMateriaId,
                    Fecha = fecha,
                    Estado = estado,
                    Observacion = fila.Observacion,
                    CargadoPorUsuarioId = usuarioId,
                    CreadoEn = ahora,
                    ModificadoEn = ahora
                };
                _asistenciaRepository.RegistrarClase(clases[fila.AlumnoId]);
            }
        }

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<PlanillaClaseDto>(TipoResultado.Conflicto, "La planilla fue modificada concurrentemente.");
        }

        return ObtenerPlanillaClase(dto.AsignacionMateriaId, fecha, usuarioId);
    }

    public ResultadoServicio<string> ResolverInconsistencia(
        int asistenciaClaseId,
        ResolverInconsistenciaDto dto,
        int usuarioId)
    {
        AsistenciaClase? clase = _asistenciaRepository.ObtenerClasePorId(asistenciaClaseId);
        if (clase is null)
            return Fallido<string>(TipoResultado.NoEncontrado, "La asistencia de aula no existe.");

        AsistenciaDiaria? entrada = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(clase.AlumnoId, clase.Fecha);
        string? tipoActual = ObtenerTipoInconsistencia(entrada, clase);
        if (tipoActual != dto.Tipo)
            return Fallido<string>(TipoResultado.Conflicto, "La inconsistencia ya no está vigente. Actualizá el panel e intentá nuevamente.");

        if (InconsistenciaYaAtendida(clase, entrada, dto.Tipo))
            return Fallido<string>(TipoResultado.Conflicto, "La inconsistencia ya fue atendida.");

        if (entrada is null)
            return Fallido<string>(TipoResultado.Invalido, "La inconsistencia no tiene una entrada diaria para actualizar.");

        DateTime ahora = _reloj.AhoraUtc();
        string accion = dto.Accion.Trim();
        switch (dto.Tipo, accion)
        {
            case (TiposInconsistencia.AusenteEntradaPresenteAula, "Tardanza"):
                entrada.Estado = EstadoAsistencia.Tardanza;
                entrada.Tardanza = true;
                entrada.HoraIngreso = TimeOnly.FromDateTime(ahora);
                break;
            case (TiposInconsistencia.AusenteEntradaPresenteAula, "AusenciaJustificada"):
                entrada.Estado = EstadoAsistencia.AusenteJustificado;
                entrada.Tardanza = false;
                entrada.HoraIngreso = null;
                break;
            case (TiposInconsistencia.AusenteEntradaPresenteAula, "Ausencia"):
            case (TiposInconsistencia.PresenteEntradaAusenteAula, "Ausencia"):
                entrada.Estado = EstadoAsistencia.Ausente;
                entrada.Tardanza = false;
                entrada.HoraIngreso = null;
                break;
            case (TiposInconsistencia.PresenteEntradaAusenteAula, "Retiro"):
                if (string.IsNullOrWhiteSpace(dto.Observacion))
                    return Fallido<string>(TipoResultado.Invalido, "El motivo de retiro es obligatorio.");
                entrada.HoraRetiro = TimeOnly.FromDateTime(ahora);
                entrada.MotivoRetiro = dto.Observacion.Trim();
                break;
            default:
                return Fallido<string>(TipoResultado.Invalido, "La acción no está permitida para esta inconsistencia.");
        }

        if (!string.IsNullOrWhiteSpace(dto.Observacion))
            entrada.Observacion = dto.Observacion.Trim();
        entrada.CargadoPorUsuarioId = usuarioId;
        entrada.ModificadoEn = ahora;
        _asistenciaRepository.RegistrarInconsistenciaAtendida(new InconsistenciaAtendida
        {
            AsistenciaClaseId = clase.Id,
            Tipo = dto.Tipo,
            AsistenciaClaseModificadoEn = clase.ModificadoEn,
            AsistenciaDiariaModificadoEn = entrada.ModificadoEn,
            Accion = accion,
            UsuarioId = usuarioId,
            AtendidaEn = ahora
        });

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<string>(TipoResultado.Conflicto, "La inconsistencia fue modificada concurrentemente y no pudo resolverse.");
        }

        return ResultadoServicio<string>.Correcto("Inconsistencia resuelta y registrada en el historial.");
    }

    public ResultadoServicio<string> EliminarInconsistencia(
        int asistenciaClaseId,
        EliminarInconsistenciaDto dto,
        int usuarioId)
    {
        AsistenciaClase? clase = _asistenciaRepository.ObtenerClasePorId(asistenciaClaseId);
        if (clase is null)
            return Fallido<string>(TipoResultado.NoEncontrado, "La asistencia de aula no existe.");

        AsistenciaDiaria? entrada = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(clase.AlumnoId, clase.Fecha);
        if (ObtenerTipoInconsistencia(entrada, clase) != dto.Tipo)
            return Fallido<string>(TipoResultado.Conflicto, "La inconsistencia ya no está vigente. Actualizá el panel e intentá nuevamente.");

        if (InconsistenciaYaAtendida(clase, entrada, dto.Tipo))
            return Fallido<string>(TipoResultado.Conflicto, "La inconsistencia ya fue atendida.");

        DateTime ahora = _reloj.AhoraUtc();
        _asistenciaRepository.RegistrarInconsistenciaAtendida(new InconsistenciaAtendida
        {
            AsistenciaClaseId = clase.Id,
            Tipo = dto.Tipo,
            AsistenciaClaseModificadoEn = clase.ModificadoEn,
            AsistenciaDiariaModificadoEn = entrada?.ModificadoEn ?? DateTime.MinValue,
            Accion = "Eliminada",
            UsuarioId = usuarioId,
            AtendidaEn = ahora
        });

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<string>(TipoResultado.Conflicto, "La inconsistencia fue modificada concurrentemente y no pudo eliminarse.");
        }

        return ResultadoServicio<string>.Correcto("Inconsistencia eliminada y conservada en el historial.");
    }

    public ResultadoServicio<List<EntradaAlumnoDto>> ObtenerEntradasCurso(AnioCurso curso, DateOnly fecha, int usuarioId)
    {
        Usuario? usuario = _usuarioRepository.ObtenerPorId(usuarioId);
        if (usuario is null || !usuario.Activo)
            return Fallido<List<EntradaAlumnoDto>>(TipoResultado.NoEncontrado, "El usuario no existe o está inactivo.");

        if (_usuarioRepository.ObtenerRol(usuarioId) == "Docente")
        {
            Docente? docente = _docenteRepository.ObtenerPorIdConUsuario(usuarioId);
            bool tieneAsignacion = docente is not null
                && docente.Activo
                && _asignacionRepository.ObtenerActivasPorCurso(curso)
                    .Any(asignacion => asignacion.DocenteId == docente.Id);

            if (!tieneAsignacion)
                return Fallido<List<EntradaAlumnoDto>>(TipoResultado.Invalido, "El docente no está asignado a este curso.");
        }

        fecha = NormalizarFecha(fecha);
        List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(curso);
        List<AsistenciaDiaria> entradas = _asistenciaRepository.ObtenerEntradasPorAlumnosYFecha(alumnos.Select(a => a.Id), fecha);
        Dictionary<int, AsistenciaDiaria> porAlumno = entradas.ToDictionary(a => a.AlumnoId);

        List<AsistenciaClase> clasesDelDia = _asistenciaRepository
            .ObtenerClasesPorAlumnosYFecha(alumnos.Select(a => a.Id), fecha);
        Dictionary<int, List<AsistenciaClase>> clasesPorAlumno = clasesDelDia
            .GroupBy(clase => clase.AlumnoId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.ToList());
        HashSet<(int, string, DateTime, DateTime)> atendidasPorVersion = _asistenciaRepository
            .ObtenerInconsistenciasAtendidas(clasesDelDia.Select(clase => clase.Id))
            .Select(item => (item.AsistenciaClaseId, item.Tipo, item.AsistenciaClaseModificadoEn, item.AsistenciaDiariaModificadoEn))
            .ToHashSet();

        return ResultadoServicio<List<EntradaAlumnoDto>>.Correcto(alumnos.Select(alumno =>
        {
            porAlumno.TryGetValue(alumno.Id, out AsistenciaDiaria? entrada);
            clasesPorAlumno.TryGetValue(alumno.Id, out List<AsistenciaClase>? clasesAlumno);
            clasesAlumno ??= [];

            List<InconsistenciaAlumnoDto> detallesInconsistencia =
                CalcularDetallesInconsistencia(entrada, clasesAlumno, atendidasPorVersion);
            List<string> inconsistencias = detallesInconsistencia
                .Select(detalle => detalle.Mensaje)
                .Distinct()
                .ToList();

            return new EntradaAlumnoDto
            {
                AlumnoId = alumno.Id,
                NombreCompleto = $"{alumno.Nombre} {alumno.Apellido}",
                Estado = entrada?.Estado,
                HoraIngreso = entrada?.HoraIngreso,
                HoraRetiro = entrada?.HoraRetiro,
                MotivoRetiro = entrada?.MotivoRetiro,
                TieneInconsistencia = detallesInconsistencia.Count > 0,
                Inconsistencias = inconsistencias,
                DetallesInconsistencia = detallesInconsistencia
            };
        }).ToList());
    }

    public ResultadoServicio<List<AsistenciaResponseDto>> MarcarPresentesCurso(MarcarPresentesCursoDto dto, int usuarioId)
    {  //  MarcarPresentesCursoDto =  dto.Fecha + dto.Curso
        DateOnly fecha = NormalizarFecha(dto.Fecha);
        if (fecha < _reloj.HoyArgentina() && string.IsNullOrWhiteSpace(dto.Observacion))
            return Fallido<List<AsistenciaResponseDto>>(TipoResultado.Invalido, "La carga retroactiva requiere un motivo.");

        string? observacion = string.IsNullOrWhiteSpace(dto.Observacion) ? null : dto.Observacion.Trim();
        List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(dto.Curso);
        List<AsistenciaDiaria> entradas = _asistenciaRepository.ObtenerEntradasPorAlumnosYFecha(alumnos.Select(a => a.Id), fecha);
        Dictionary<int, AsistenciaDiaria> porAlumno = entradas.ToDictionary(a => a.AlumnoId);
        DateTime ahora = _reloj.AhoraUtc();
        var respuestas = new List<AsistenciaResponseDto>();

        foreach (Alumno alumno in alumnos)
        {
            if (porAlumno.TryGetValue(alumno.Id, out AsistenciaDiaria? entrada))
            {
                string mensaje = "La entrada existente no fue modificada.";
                if (observacion is not null && string.IsNullOrWhiteSpace(entrada.Observacion))
                {
                    entrada.Observacion = observacion;
                    entrada.CargadoPorUsuarioId = usuarioId;
                    entrada.ModificadoEn = ahora;
                    mensaje = "Motivo de carga registrado en la entrada existente.";
                }

                respuestas.Add(Respuesta(entrada, alumno, mensaje));
                continue;
            }

            entrada = new AsistenciaDiaria
            {
                AlumnoId = alumno.Id,
                Fecha = fecha,
                Estado = EstadoAsistencia.Presente,
                Observacion = observacion,
                Tardanza = false,
                CargadoPorUsuarioId = usuarioId,
                CreadoEn = ahora,
                ModificadoEn = ahora
            };
            _asistenciaRepository.RegistrarEntrada(entrada);
            respuestas.Add(Respuesta(entrada, alumno, "Entrada marcada como presente."));
        }

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<List<AsistenciaResponseDto>>(TipoResultado.Conflicto, "Las entradas fueron modificadas concurrentemente.");
        }

        return ResultadoServicio<List<AsistenciaResponseDto>>.Correcto(respuestas);
    }

    public ResultadoServicio<List<SyncResultadoDto>> SincronizarEntradasDiarias(
        IReadOnlyCollection<EntradaDiariaSyncDto> lotes,
        int usuarioId)
    {
        if (lotes.Count == 0)
            return ResultadoServicio<List<SyncResultadoDto>>.Correcto([]);

        var resultados = new List<SyncResultadoDto>();

        foreach (EntradaDiariaSyncDto item in lotes)
        {
            Guid operacionId = item.OperacionId;
            if (operacionId == Guid.Empty)
            {
                resultados.Add(Rechazado(operacionId, "El operacionId es obligatorio."));
                continue;
            }

            if (item.Fecha == default || item.UpdatedAtUtc == default || item.UpdatedAtUtc.Kind == DateTimeKind.Unspecified)
            {
                resultados.Add(Rechazado(operacionId, "fecha y updatedAtUtc en UTC son obligatorios."));
                continue;
            }

            if (item.Fecha < _reloj.HoyArgentina() && string.IsNullOrWhiteSpace(item.Observacion))
            {
                resultados.Add(Rechazado(operacionId, "La carga retroactiva requiere un motivo."));
                continue;
            }

            DateTime updatedAt = NormalizarUtc(item.UpdatedAtUtc);
            if (updatedAt > _reloj.AhoraUtc().AddHours(24))
            {
                resultados.Add(Rechazado(operacionId, "El reloj del cliente informa una fecha demasiado futura.", TipoResultado.Conflicto));
                continue;
            }

            if (!EsEstadoDiario(item.Estado))
            {
                resultados.Add(Rechazado(operacionId, "El estado no es válido para la entrada diaria."));
                continue;
            }

            if (EsTardanza(item.Estado) && item.HoraIngreso is null)
            {
                resultados.Add(Rechazado(operacionId, "La hora de ingreso es obligatoria para una tardanza."));
                continue;
            }

            DateOnly fecha = item.Fecha;
            AsistenciaDiaria? porOperacion = _asistenciaRepository.ObtenerEntradaPorSyncUUID(operacionId);
            if (porOperacion is not null)
            {
                if (CoincideEntrada(porOperacion, item))
                    resultados.Add(Aplicado(operacionId, "yaaplicado", porOperacion, porOperacion.Id));
                else
                    resultados.Add(Rechazado(operacionId, "El operacionId ya se utilizó con otros datos.", TipoResultado.Conflicto));
                continue;
            }

            Alumno? alumno = _alumnoRepository.ObtenerPorId(item.AlumnoId);
            if (alumno is null || !alumno.Activo)
            {
                resultados.Add(Rechazado(operacionId, "El alumno no existe o está dado de baja."));
                continue;
            }

            AsistenciaDiaria? existente = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(item.AlumnoId, fecha);

            if (existente is not null)
            {
                if (updatedAt < existente.ModificadoEn)
                {
                    resultados.Add(new SyncResultadoDto
                    {
                        OperacionId = operacionId,
                        Resultado = "ignoradoservidormasnuevo",
                        Mensaje = "El servidor conserva una modificación más reciente.",
                        RegistroId = existente.Id,
                        ServerModificadoEn = existente.ModificadoEn
                    });
                    continue;
                }

                if (updatedAt == existente.ModificadoEn)
                {
                    if (CoincideEntrada(existente, item))
                    {
                        existente.SyncUUID = operacionId;
                        try { _asistenciaRepository.Guardar(); }
                        catch (DbUpdateException) { _asistenciaRepository.Descartar(existente); resultados.Add(Rechazado(operacionId, "No pudo confirmarse la operación.", TipoResultado.Conflicto)); continue; }
                        resultados.Add(Aplicado(operacionId, "yaaplicado", existente, existente.Id));
                    }
                    else
                    {
                        resultados.Add(new SyncResultadoDto
                        {
                            OperacionId = operacionId,
                            Resultado = "conflicto",
                            Mensaje = "El mismo timestamp corresponde a datos distintos.",
                            RegistroId = existente.Id,
                            ServerModificadoEn = existente.ModificadoEn
                        });
                    }
                    continue;
                }

                existente.Estado = item.Estado;
                existente.Observacion = item.Observacion;
                existente.HoraIngreso = EsTardanza(item.Estado) ? item.HoraIngreso : null;
                existente.Tardanza = EsTardanza(item.Estado);
                existente.CargadoPorUsuarioId = usuarioId;
                existente.ModificadoEn = updatedAt;
                existente.SyncUUID = operacionId;

                try { _asistenciaRepository.Guardar(); }
                catch (DbUpdateException) { _asistenciaRepository.Descartar(existente); resultados.Add(Rechazado(operacionId, "La entrada no pudo sincronizarse.", TipoResultado.Conflicto)); continue; }

                resultados.Add(Aplicado(operacionId, "aplicado", existente, existente.Id));
                continue;
            }

            DateTime ahora = _reloj.AhoraUtc();
            var nuevo = new AsistenciaDiaria
            {
                AlumnoId = item.AlumnoId,
                Fecha = fecha,
                Estado = item.Estado,
                Observacion = item.Observacion,
                HoraIngreso = EsTardanza(item.Estado) ? item.HoraIngreso : null,
                Tardanza = EsTardanza(item.Estado),
                CargadoPorUsuarioId = usuarioId,
                CreadoEn = ahora,
                ModificadoEn = updatedAt,
                SyncUUID = operacionId
            };
            _asistenciaRepository.RegistrarEntrada(nuevo);

            try { _asistenciaRepository.Guardar(); }
            catch (DbUpdateException) { _asistenciaRepository.Descartar(nuevo); resultados.Add(Rechazado(operacionId, "La entrada no pudo crearse.", TipoResultado.Conflicto)); continue; }

            resultados.Add(Aplicado(operacionId, "aplicado", nuevo, nuevo.Id));
        }

        return ResultadoServicio<List<SyncResultadoDto>>.Correcto(resultados);
    }

    public ResultadoServicio<List<SyncResultadoDto>> SincronizarPlanillasClase(
        IReadOnlyCollection<PlanillaClaseSyncDto> lotes,
        int usuarioId)
    {
        if (lotes.Count == 0)
            return ResultadoServicio<List<SyncResultadoDto>>.Correcto([]);

        var resultados = new List<SyncResultadoDto>();

        foreach (PlanillaClaseSyncDto item in lotes)
        {
            Guid operacionId = item.OperacionId;
            if (operacionId == Guid.Empty)
            {
                resultados.Add(Rechazado(operacionId, "El operacionId es obligatorio."));
                continue;
            }

            if (item.Fecha == default || item.UpdatedAtUtc == default || item.UpdatedAtUtc.Kind == DateTimeKind.Unspecified)
            {
                resultados.Add(Rechazado(operacionId, "fecha y updatedAtUtc en UTC son obligatorios."));
                continue;
            }

            DateTime updatedAt = NormalizarUtc(item.UpdatedAtUtc);
            if (updatedAt > _reloj.AhoraUtc().AddHours(24))
            {
                resultados.Add(Rechazado(operacionId, "El reloj del cliente informa una fecha demasiado futura.", TipoResultado.Conflicto));
                continue;
            }

            ResultadoServicio<AsignacionMateria> autorizacion = ValidarAsignacion(item.AsignacionMateriaId, usuarioId);
            if (autorizacion.Tipo != TipoResultado.Ok)
            {
                resultados.Add(Rechazado(operacionId, autorizacion.Mensaje, autorizacion.Tipo));
                continue;
            }

            Alumno? alumno = _alumnoRepository.ObtenerPorId(item.AlumnoId);
            if (alumno is null || !alumno.Activo || alumno.Curso != autorizacion.Dato!.Curso)
            {
                resultados.Add(Rechazado(operacionId, "El alumno no existe o no pertenece al curso de la asignación."));
                continue;
            }

            if (item.Estado is not (EstadoAsistencia.Presente or EstadoAsistencia.Ausente))
            {
                resultados.Add(Rechazado(operacionId, "La asistencia de aula solo admite Presente o Ausente."));
                continue;
            }

            DateOnly fecha = item.Fecha;
            AsistenciaDiaria? entrada = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(item.AlumnoId, fecha);
            if (entrada?.HoraRetiro is not null)
            {
                resultados.Add(Rechazado(operacionId, "El alumno fue retirado y no puede modificarse desde el panel docente."));
                continue;
            }

            EstadoAsistencia estadoClase = entrada?.Estado == EstadoAsistencia.AusenteJustificado
                ? EstadoAsistencia.AusenteJustificado
                : item.Estado;

            AsistenciaClase? porOperacion = _asistenciaRepository.ObtenerClasePorSyncUUID(operacionId);
            if (porOperacion is not null)
            {
                if (CoincideClase(porOperacion, item, estadoClase))
                    resultados.Add(AplicadoClase(operacionId, "yaaplicado", porOperacion));
                else
                    resultados.Add(Rechazado(operacionId, "El operacionId ya se utilizó con otros datos.", TipoResultado.Conflicto));
                continue;
            }

            AsistenciaClase? existente = _asistenciaRepository.ObtenerClasePorAlumnoMateriaYFecha(item.AlumnoId, item.AsignacionMateriaId, fecha);
            if (existente is not null)
            {
                if (updatedAt < existente.ModificadoEn)
                {
                    resultados.Add(new SyncResultadoDto
                    {
                        OperacionId = operacionId,
                        Resultado = "ignoradoservidormasnuevo",
                        Mensaje = "El servidor conserva una modificación más reciente.",
                        RegistroId = existente.Id,
                        ServerModificadoEn = existente.ModificadoEn
                    });
                    continue;
                }

                if (updatedAt == existente.ModificadoEn)
                {
                    if (existente.Estado == estadoClase && existente.Observacion == item.Observacion)
                    {
                        existente.SyncUUID = operacionId;
                        try { _asistenciaRepository.Guardar(); }
                        catch (DbUpdateException) { _asistenciaRepository.Descartar(existente); resultados.Add(Rechazado(operacionId, "No pudo confirmarse la operación.", TipoResultado.Conflicto)); continue; }
                        resultados.Add(AplicadoClase(operacionId, "yaaplicado", existente));
                    }
                    else
                    {
                        resultados.Add(new SyncResultadoDto
                        {
                            OperacionId = operacionId,
                            Resultado = "conflicto",
                            Mensaje = "El mismo timestamp corresponde a datos distintos.",
                            RegistroId = existente.Id,
                            ServerModificadoEn = existente.ModificadoEn
                        });
                    }
                    continue;
                }

                existente.Estado = estadoClase;
                existente.Observacion = item.Observacion;
                existente.CargadoPorUsuarioId = usuarioId;
                existente.ModificadoEn = updatedAt;
                existente.SyncUUID = operacionId;

                try { _asistenciaRepository.Guardar(); }
                catch (DbUpdateException) { _asistenciaRepository.Descartar(existente); resultados.Add(Rechazado(operacionId, "La asistencia de aula no pudo sincronizarse.", TipoResultado.Conflicto)); continue; }

                resultados.Add(AplicadoClase(operacionId, "aplicado", existente));
                continue;
            }

            DateTime ahora = _reloj.AhoraUtc();
            var nuevo = new AsistenciaClase
            {
                AlumnoId = item.AlumnoId,
                AsignacionMateriaId = item.AsignacionMateriaId,
                Fecha = fecha,
                Estado = estadoClase,
                Observacion = item.Observacion,
                CargadoPorUsuarioId = usuarioId,
                CreadoEn = ahora,
                ModificadoEn = updatedAt,
                SyncUUID = operacionId
            };
            _asistenciaRepository.RegistrarClase(nuevo);

            try { _asistenciaRepository.Guardar(); }
            catch (DbUpdateException) { _asistenciaRepository.Descartar(nuevo); resultados.Add(Rechazado(operacionId, "La asistencia de aula no pudo crearse.", TipoResultado.Conflicto)); continue; }

            resultados.Add(AplicadoClase(operacionId, "aplicado", nuevo));
        }

        return ResultadoServicio<List<SyncResultadoDto>>.Correcto(resultados);
    }

    public ResultadoServicio<List<ClaseDocenteDto>> ObtenerClasesDocente(int usuarioId)
    {
        Usuario? usuario = _usuarioRepository.ObtenerPorId(usuarioId);
        if (usuario is null || !usuario.Activo)
            return Fallido<List<ClaseDocenteDto>>(TipoResultado.NoEncontrado, "El usuario no existe o está inactivo.");

        if (_usuarioRepository.ObtenerRol(usuarioId) != "Docente")
            return Fallido<List<ClaseDocenteDto>>(TipoResultado.Invalido, "La operación corresponde a un Docente.");

        Docente? docente = _docenteRepository.ObtenerPorIdConUsuario(usuarioId);
        if (docente is null || !docente.Activo)
            return Fallido<List<ClaseDocenteDto>>(TipoResultado.NoEncontrado, "El docente no existe o está inactivo.");

        List<AsignacionMateria> asignaciones = _asignacionRepository.ObtenerActivasPorDocente(docente.Id);
        List<ClaseDocenteDto> resultado = asignaciones.Select(asignacion => new ClaseDocenteDto
        {
            AsignacionMateriaId = asignacion.Id,
            Curso = (int)asignacion.Curso,
            MateriaId = asignacion.MateriaId,
            MateriaNombre = asignacion.Materia.Nombre
        }).ToList();

        return ResultadoServicio<List<ClaseDocenteDto>>.Correcto(resultado);
    }

    private ResultadoServicio<AsignacionMateria> ValidarAsignacion(int asignacionMateriaId, int usuarioId)
    {
        AsignacionMateria? asignacion = _asignacionRepository.ObtenerPorIdConDetalle(asignacionMateriaId);
        if (asignacion is null || !asignacion.Activo || !asignacion.Docente.Activo)
            return Fallido<AsignacionMateria>(TipoResultado.NoEncontrado, "La asignación no existe o está inactiva.");

        Usuario? usuario = _usuarioRepository.ObtenerPorId(usuarioId);
        if (usuario is null || !usuario.Activo)
            return Fallido<AsignacionMateria>(TipoResultado.NoEncontrado, "El usuario no existe o está inactivo.");

        string? rol = _usuarioRepository.ObtenerRol(usuarioId);
        if (rol != "Admin")
        {
            Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(asignacion.DocenteId);
            if (rol != "Docente" || docente is null || docente.UsuarioId != usuarioId || !docente.Activo)
                return Fallido<AsignacionMateria>(TipoResultado.Invalido, "El docente no está autorizado para esta asignación.");
        }

        return ResultadoServicio<AsignacionMateria>.Correcto(asignacion);
    }

    private FilaPlanillaClaseDto ConstruirFila(
        Alumno alumno,
        AsistenciaDiaria? entrada,
        AsistenciaClase? clase,
        IReadOnlySet<(int, string, DateTime, DateTime)> atendidasPorVersion)
    {
        EstadoAsistencia estadoHeredado = entrada?.HoraRetiro is not null
            ? EstadoAsistencia.AusenteJustificadoRetiro
            : entrada?.Estado switch
            {
                EstadoAsistencia.Presente => EstadoAsistencia.Presente,
                EstadoAsistencia.Tardanza => EstadoAsistencia.Presente,
                EstadoAsistencia.TardanzaJustificada => EstadoAsistencia.Presente,
                EstadoAsistencia.AusenteJustificado => EstadoAsistencia.AusenteJustificado,
                _ => EstadoAsistencia.Ausente
            };
        EstadoAsistencia estado = entrada?.HoraRetiro is not null
            ? EstadoAsistencia.AusenteJustificadoRetiro
            : clase?.Estado ?? estadoHeredado;
        string? tipoInconsistencia = clase is null ? null : ObtenerTipoInconsistencia(entrada, clase);
        string? inconsistencia = tipoInconsistencia is null
            || atendidasPorVersion.Contains((
                clase!.Id,
                tipoInconsistencia,
                clase.ModificadoEn,
                entrada?.ModificadoEn ?? DateTime.MinValue))
                    ? null
                    : ObtenerMensajeInconsistencia(tipoInconsistencia);

        return new FilaPlanillaClaseDto
        {
            AlumnoId = alumno.Id,
            Dni = alumno.Dni,
            Nombre = alumno.Nombre,
            Apellido = alumno.Apellido,
            Estado = estado,
            Observacion = clase?.Observacion ?? entrada?.MotivoRetiro,
            Inconsistencia = inconsistencia
        };
    }

    private List<InconsistenciaAlumnoDto> CalcularDetallesInconsistencia(
        AsistenciaDiaria? entrada,
        IEnumerable<AsistenciaClase> clases,
        IReadOnlySet<(int, string, DateTime, DateTime)> atendidasPorVersion)
    {
        var detalles = new List<InconsistenciaAlumnoDto>();
        foreach (AsistenciaClase clase in clases)
        {
            string? tipo = ObtenerTipoInconsistencia(entrada, clase);
            if (tipo is null || atendidasPorVersion.Contains((
                clase.Id,
                tipo,
                clase.ModificadoEn,
                entrada?.ModificadoEn ?? DateTime.MinValue)))
            {
                continue;
            }

            AsignacionMateria? asignacion = _asignacionRepository.ObtenerPorIdConDetalle(clase.AsignacionMateriaId);
            detalles.Add(new InconsistenciaAlumnoDto
            {
                AsistenciaClaseId = clase.Id,
                AsignacionMateriaId = clase.AsignacionMateriaId,
                AsistenciaClaseModificadoEn = clase.ModificadoEn,
                AsistenciaDiariaModificadoEn = entrada?.ModificadoEn ?? DateTime.MinValue,
                Tipo = tipo,
                MateriaNombre = asignacion?.Materia.Nombre ?? "Materia no identificada",
                Mensaje = ObtenerMensajeInconsistencia(tipo)
            });
        }
        return detalles;
    }

    private bool InconsistenciaYaAtendida(AsistenciaClase clase, AsistenciaDiaria? entrada, string tipo) =>
        _asistenciaRepository.ObtenerInconsistenciasAtendidas([clase.Id]).Any(item =>
            item.Tipo == tipo
            && item.AsistenciaClaseModificadoEn == clase.ModificadoEn
            && item.AsistenciaDiariaModificadoEn == (entrada?.ModificadoEn ?? DateTime.MinValue));

    private static string? ObtenerTipoInconsistencia(AsistenciaDiaria? entrada, AsistenciaClase clase)
    {
        if (entrada?.HoraRetiro is not null)
            return clase.Estado == EstadoAsistencia.Presente
                ? TiposInconsistencia.RetiroEntradaPresenteAula
                : null;

        if (entrada?.Estado is EstadoAsistencia.Ausente or EstadoAsistencia.AusenteJustificado
            && clase.Estado == EstadoAsistencia.Presente)
        {
            return TiposInconsistencia.AusenteEntradaPresenteAula;
        }

        if (entrada?.Estado is EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada
            && clase.Estado == EstadoAsistencia.Ausente)
        {
            return TiposInconsistencia.PresenteEntradaAusenteAula;
        }

        return null;
    }

    private static string ObtenerMensajeInconsistencia(string tipo) => tipo switch
    {
        TiposInconsistencia.RetiroEntradaPresenteAula => "El alumno figura retirado y apareció presente en una clase posterior.",
        TiposInconsistencia.AusenteEntradaPresenteAula => "El alumno figuraba ausente en la entrada y apareció en clase.",
        TiposInconsistencia.PresenteEntradaAusenteAula => "El alumno figuraba presente en la entrada y no aparece en clase.",
        _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, "Tipo de inconsistencia desconocido.")
    };

    private static bool EsTardanza(EstadoAsistencia estado) =>
        estado is EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada;

    private static bool EsEstadoDiario(EstadoAsistencia estado) =>
        estado is EstadoAsistencia.Presente or EstadoAsistencia.Ausente or EstadoAsistencia.Tardanza
            or EstadoAsistencia.TardanzaJustificada or EstadoAsistencia.AusenteJustificado;

    private static bool CoincideEntrada(AsistenciaDiaria registro, EntradaDiariaSyncDto item) =>
        registro.AlumnoId == item.AlumnoId
        && registro.Fecha == item.Fecha
        && registro.Estado == item.Estado
        && registro.Observacion == item.Observacion
        && registro.HoraIngreso == (EsTardanza(item.Estado) ? item.HoraIngreso : null);

    private static bool CoincideClase(AsistenciaClase registro, PlanillaClaseSyncDto item, EstadoAsistencia estado) =>
        registro.AlumnoId == item.AlumnoId
        && registro.AsignacionMateriaId == item.AsignacionMateriaId
        && registro.Fecha == item.Fecha
        && registro.Estado == estado
        && registro.Observacion == item.Observacion;

    private static DateTime NormalizarUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();

    private static SyncResultadoDto Rechazado(Guid operacionId, string mensaje, TipoResultado tipo = TipoResultado.Invalido) => new()
    {
        OperacionId = operacionId,
        Resultado = tipo == TipoResultado.Conflicto ? "conflicto" : "rechazado",
        Mensaje = mensaje
    };

    private static SyncResultadoDto Aplicado(Guid operacionId, string resultado, RegistroAsistencia registro, int registroId) => new()
    {
        OperacionId = operacionId,
        Resultado = resultado,
        Mensaje = resultado == "yaaplicado" ? "La operación ya fue aplicada." : "Operación aplicada.",
        RegistroId = registroId,
        ServerModificadoEn = registro.ModificadoEn
    };

    private static SyncResultadoDto AplicadoClase(Guid operacionId, string resultado, AsistenciaClase registro) => new()
    {
        OperacionId = operacionId,
        Resultado = resultado,
        Mensaje = resultado == "yaaplicado" ? "La operación ya fue aplicada." : "Operación aplicada.",
        RegistroId = registro.Id,
        ServerModificadoEn = registro.ModificadoEn
    };

    private DateOnly NormalizarFecha(DateOnly fecha) =>
        fecha == default ? _reloj.HoyArgentina() : fecha;

    private static AsistenciaResponseDto Respuesta(int id, Alumno alumno, EstadoAsistencia estado, string mensaje) => new()
    {
        Id = id,
        AlumnoId = alumno.Id,
        NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
        EstadoFinal = estado.ToString(),
        Mensaje = mensaje
    };

    private static AsistenciaResponseDto Respuesta(AsistenciaDiaria entrada, Alumno alumno, string mensaje) => new()
    {
        Id = entrada.Id,
        AlumnoId = alumno.Id,
        NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
        EstadoFinal = entrada.Estado.ToString(),
        Mensaje = mensaje,
        HoraIngreso = entrada.HoraIngreso,
        HoraRetiro = entrada.HoraRetiro,
        MotivoRetiro = entrada.MotivoRetiro,
        Observacion = entrada.Observacion
    };

    private static ResultadoServicio<T> Fallido<T>(TipoResultado tipo, string mensaje) =>
        ResultadoServicio<T>.Fallido(tipo, mensaje);
}
