namespace Asistencia_BusinessLayer.DTOs;

public sealed class EntradaDiariaSyncDto
{
    public Guid OperacionId { get; init; }
    public int AlumnoId { get; init; }
    public DateOnly Fecha { get; init; }
    public Asistencia_DataAccessLayer.Models.enums.EstadoAsistencia Estado { get; init; }
    public TimeOnly? HoraIngreso { get; init; }
    public string? Observacion { get; init; }
    public DateTime UpdatedAtUtc { get; init; }
}
