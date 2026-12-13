namespace Asistencia_BusinessLayer.DTOs;

public sealed class SyncResultadoDto
{
    public Guid OperacionId { get; init; }
    public string Resultado { get; init; } = "rechazado";
    public string? Mensaje { get; init; }
    public int? RegistroId { get; init; }
    public DateTime? ServerModificadoEn { get; init; }
}
