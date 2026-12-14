using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class RegistrarEntradaDto
{
    public int AlumnoId { get; set; }
    public DateOnly Fecha { get; set; }
    public EstadoAsistencia Estado { get; set; }
    public TimeOnly? HoraIngreso { get; set; }
    public string? Observacion { get; set; }
}
