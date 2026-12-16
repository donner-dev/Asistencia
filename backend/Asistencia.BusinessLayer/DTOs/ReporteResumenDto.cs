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
}
