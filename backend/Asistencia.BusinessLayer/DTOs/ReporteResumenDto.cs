using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class ReporteResumenDto
{
    public int Presentes { get; init; }
    public int AusentesInjustificados { get; init; }
    public int AusentesJustificados { get; init; }
    public int Tardanzas { get; init; }
    public int TardanzasJustificadas { get; init; }
    public int Retiros { get; init; }
    public int Inconsistencias { get; init; }
    public int InconsistenciasPendientes { get; init; }
    public int InconsistenciasResueltas { get; init; }
    public List<ReporteAsistenciaDiariaDto> RegistrosDiarios { get; init; } = [];
}

public sealed class ReporteAsistenciaDiariaDto
{
    public int RegistroId { get; init; }
    public int AlumnoId { get; init; }
    public DateOnly Fecha { get; init; }
    public EstadoAsistencia Estado { get; init; }
    public TimeOnly? HoraIngreso { get; init; }
    public TimeOnly? HoraRetiro { get; init; }
    public string? MotivoRetiro { get; init; }
    public string? Observacion { get; init; }
}
