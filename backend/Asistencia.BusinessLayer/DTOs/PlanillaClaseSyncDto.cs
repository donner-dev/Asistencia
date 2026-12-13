namespace Asistencia_BusinessLayer.DTOs;

public sealed class PlanillaClaseSyncDto
{
    public Guid OperacionId { get; init; }
    public int AlumnoId { get; init; }
    public int AsignacionMateriaId { get; init; }
    public DateOnly Fecha { get; init; }
    public Asistencia_DataAccessLayer.Models.enums.EstadoAsistencia Estado { get; init; }
    public string? Observacion { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}
