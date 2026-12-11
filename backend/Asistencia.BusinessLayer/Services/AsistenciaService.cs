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
        Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);
        if (alumno is null || !alumno.Activo)
            return Fallido<AsistenciaResponseDto>(TipoResultado.NoEncontrado, "El alumno no existe o está dado de baja.");

        if (!EsEstadoDiario(dto.Estado))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El estado no es válido para la entrada diaria.");

        if (EsTardanza(dto.Estado) && dto.HoraIngreso is null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "La hora de ingreso es obligatoria para una tardanza.");

        AsistenciaDiaria? existente = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(dto.AlumnoId, fecha);
        if (existente is not null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "Ya existe una entrada para el alumno en esa fecha.");

        DateTime ahora = _reloj.AhoraUtc();
        var registro = new AsistenciaDiaria
        {
            AlumnoId = dto.AlumnoId,
            Fecha = fecha,
            Estado = dto.Estado,
            Observacion = dto.Observacion,
            CargadoPorUsuarioId = usuarioId,
            CreadoEn = ahora,
            ModificadoEn = ahora,
            Tardanza = EsTardanza(dto.Estado),
            HoraIngreso = dto.HoraIngreso
        };

        try
        {
            _asistenciaRepository.RegistrarEntrada(registro);
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "La entrada ya fue registrada por otra operación.");
        }

        return ResultadoServicio<AsistenciaResponseDto>.Correcto(Respuesta(registro.Id, alumno, dto.Estado, "Entrada registrada correctamente."));
    }

    public ResultadoServicio<AsistenciaResponseDto> RegistrarRetiro(
        RegistrarRetiroDto dto,
        int usuarioId)
    {
        DateOnly fecha = NormalizarFecha(dto.Fecha);
        Alumno? alumno = _alumnoRepository.ObtenerPorId(dto.AlumnoId);
        if (alumno is null || !alumno.Activo)
            return Fallido<AsistenciaResponseDto>(TipoResultado.NoEncontrado, "El alumno no existe o está dado de baja.");

        if (string.IsNullOrWhiteSpace(dto.Motivo))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El motivo de retiro es obligatorio.");

        AsistenciaDiaria? entrada = _asistenciaRepository.ObtenerEntradaPorAlumnoYFecha(dto.AlumnoId, fecha);
        if (entrada is null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "El alumno debe tener una entrada registrada antes de retirarse.");

        if (entrada.Estado is not (EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada))
            return Fallido<AsistenciaResponseDto>(TipoResultado.Invalido, "Solo puede retirarse un alumno que estuvo presente ese día.");

        if (entrada.HoraRetiro is not null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "El retiro ya fue registrado.");

        entrada.HoraRetiro = dto.HoraRetiro;
        entrada.MotivoRetiro = dto.Motivo.Trim();
        entrada.ModificadoEn = _reloj.AhoraUtc();

        try
        {
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "El retiro no pudo guardarse por un conflicto concurrente.");
        }

        return ResultadoServicio<AsistenciaResponseDto>.Correcto(
            Respuesta(entrada.Id, alumno, entrada.Estado, "Retiro registrado correctamente."));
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

        if (_asistenciaRepository.ObtenerClasePorAlumnoMateriaYFecha(dto.AlumnoId, dto.AsignacionMateriaId, fecha) is not null)
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "Ya existe asistencia de aula para ese alumno y fecha.");

        DateTime ahora = _reloj.AhoraUtc();
        var registro = new AsistenciaClase
        {
            AlumnoId = dto.AlumnoId,
            AsignacionMateriaId = dto.AsignacionMateriaId,
            Fecha = fecha,
            Estado = dto.Estado,
            Observacion = dto.Observacion,
            CargadoPorUsuarioId = usuarioId,
            CreadoEn = ahora,
            ModificadoEn = ahora
        };

        try
        {
            _asistenciaRepository.RegistrarClase(registro);
            _asistenciaRepository.Guardar();
        }
        catch (DbUpdateException)
        {
            return Fallido<AsistenciaResponseDto>(TipoResultado.Conflicto, "La asistencia de aula ya fue registrada por otra operación.");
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
        Dictionary<int, AsistenciaClase> clases = _asistenciaRepository
            .ObtenerClasesPorAsignacionYFecha(asignacionMateriaId, fecha)
            .ToDictionary(a => a.AlumnoId);

        var filas = alumnos
            .Select(alumno => ConstruirFila(alumno, entradas.GetValueOrDefault(alumno.Id), clases.GetValueOrDefault(alumno.Id)))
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
            EstadoAsistencia estado = retirado ? EstadoAsistencia.AusenteJustificadoRetiro : fila.Estado;

            if (!retirado && estado is not (EstadoAsistencia.Presente or EstadoAsistencia.Ausente))
                return Fallido<PlanillaClaseDto>(TipoResultado.Invalido, "La asistencia de aula solo admite Presente o Ausente.");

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

    public ResultadoServicio<List<EntradaAlumnoDto>> ObtenerEntradasCurso(AnioCurso curso, DateOnly fecha, int usuarioId)
    {
        fecha = NormalizarFecha(fecha);
        List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(curso);
        List<AsistenciaDiaria> entradas = _asistenciaRepository.ObtenerEntradasPorAlumnosYFecha(alumnos.Select(a => a.Id), fecha);
        Dictionary<int, AsistenciaDiaria> porAlumno = entradas.ToDictionary(a => a.AlumnoId);

        return ResultadoServicio<List<EntradaAlumnoDto>>.Correcto(alumnos.Select(alumno =>
        {
            porAlumno.TryGetValue(alumno.Id, out AsistenciaDiaria? entrada);
            return new EntradaAlumnoDto
            {
                AlumnoId = alumno.Id,
                NombreCompleto = $"{alumno.Nombre} {alumno.Apellido}",
                Estado = entrada?.Estado,
                HoraIngreso = entrada?.HoraIngreso,
                HoraRetiro = entrada?.HoraRetiro,
                MotivoRetiro = entrada?.MotivoRetiro
            };
        }).ToList());
    }

    public ResultadoServicio<List<AsistenciaResponseDto>> MarcarPresentesCurso(MarcarPresentesCursoDto dto, int usuarioId)
    {
        DateOnly fecha = NormalizarFecha(dto.Fecha);
        List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(dto.Curso);
        List<AsistenciaDiaria> entradas = _asistenciaRepository.ObtenerEntradasPorAlumnosYFecha(alumnos.Select(a => a.Id), fecha);
        Dictionary<int, AsistenciaDiaria> porAlumno = entradas.ToDictionary(a => a.AlumnoId);
        DateTime ahora = _reloj.AhoraUtc();
        var respuestas = new List<AsistenciaResponseDto>();

        foreach (Alumno alumno in alumnos)
        {
            if (!porAlumno.TryGetValue(alumno.Id, out AsistenciaDiaria? entrada))
            {
                entrada = new AsistenciaDiaria
                {
                    AlumnoId = alumno.Id,
                    Fecha = fecha,
                    CargadoPorUsuarioId = usuarioId,
                    CreadoEn = ahora,
                    ModificadoEn = ahora
                };
                _asistenciaRepository.RegistrarEntrada(entrada);
            }

            entrada.Estado = EstadoAsistencia.Presente;
            entrada.Tardanza = false;
            entrada.HoraIngreso = null;
            entrada.ModificadoEn = ahora;
            respuestas.Add(Respuesta(entrada.Id, alumno, entrada.Estado, "Entrada marcada como presente."));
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

    private ResultadoServicio<AsignacionMateria> ValidarAsignacion(int asignacionMateriaId, int usuarioId)
    {
        AsignacionMateria? asignacion = _asignacionRepository.ObtenerPorIdConDetalle(asignacionMateriaId);
        if (asignacion is null || !asignacion.Activo || !asignacion.Docente.Activo)
            return Fallido<AsignacionMateria>(TipoResultado.NoEncontrado, "La asignación no existe o está inactiva.");

        Usuario? usuario = _usuarioRepository.ObtenerPorId(usuarioId);
        if (usuario is null || !usuario.Activo)
            return Fallido<AsignacionMateria>(TipoResultado.NoEncontrado, "El usuario no existe o está inactivo.");

        if (usuario.Rol != RolUsuario.Admin)
        {
            Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(asignacion.DocenteId);
            if (usuario.Rol != RolUsuario.Docente || docente is null || docente.UsuarioId != usuarioId || !docente.Activo)
                return Fallido<AsignacionMateria>(TipoResultado.Invalido, "El docente no está autorizado para esta asignación.");
        }

        return ResultadoServicio<AsignacionMateria>.Correcto(asignacion);
    }

    private FilaPlanillaClaseDto ConstruirFila(Alumno alumno, AsistenciaDiaria? entrada, AsistenciaClase? clase)
    {
        EstadoAsistencia estadoHeredado = entrada?.HoraRetiro is not null
            ? EstadoAsistencia.AusenteJustificadoRetiro
            : entrada?.Estado is EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada
                ? EstadoAsistencia.Presente
                : EstadoAsistencia.Ausente;
        EstadoAsistencia estado = entrada?.HoraRetiro is not null ? estadoHeredado : clase?.Estado ?? estadoHeredado;
        string? inconsistencia = entrada?.Estado is EstadoAsistencia.Ausente or EstadoAsistencia.AusenteJustificado
            && clase?.Estado == EstadoAsistencia.Presente
                ? "El alumno figuraba ausente en la entrada y apareció en clase."
                : entrada?.Estado is EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada
                && clase?.Estado == EstadoAsistencia.Ausente
                    ? "El alumno figuraba presente en la entrada y no aparece en clase."
                    : null;

        return new FilaPlanillaClaseDto
        {
            AlumnoId = alumno.Id,
            Estado = estado,
            Observacion = clase?.Observacion ?? entrada?.MotivoRetiro,
            Inconsistencia = inconsistencia
        };
    }

    private static bool EsTardanza(EstadoAsistencia estado) =>
        estado is EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada;

    private static bool EsEstadoDiario(EstadoAsistencia estado) =>
        estado is EstadoAsistencia.Presente or EstadoAsistencia.Ausente or EstadoAsistencia.Tardanza
            or EstadoAsistencia.TardanzaJustificada or EstadoAsistencia.AusenteJustificado;

    private DateOnly NormalizarFecha(DateOnly fecha) =>
        fecha == default ? _reloj.HoyArgentina() : fecha;

    private static AsistenciaResponseDto Respuesta(int id, Alumno alumno, EstadoAsistencia estado, string mensaje) => new()
    {
        Id = id,
        NombreAlumno = $"{alumno.Nombre} {alumno.Apellido}",
        EstadoFinal = estado.ToString(),
        Mensaje = mensaje
    };

    private static ResultadoServicio<T> Fallido<T>(TipoResultado tipo, string mensaje) =>
        ResultadoServicio<T>.Fallido(tipo, mensaje);
}
