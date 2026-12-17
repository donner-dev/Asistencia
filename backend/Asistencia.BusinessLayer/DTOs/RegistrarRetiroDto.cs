namespace Asistencia_BusinessLayer.DTOs;

public sealed class RegistrarRetiroDto
{
    public Guid? OperacionId { get; set; }
    public int AlumnoId { get; set; }
    public DateOnly Fecha { get; set; }
    public TimeOnly HoraRetiro { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
