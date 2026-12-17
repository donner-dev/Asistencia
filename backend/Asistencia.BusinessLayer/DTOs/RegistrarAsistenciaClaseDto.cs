using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class RegistrarAsistenciaClaseDto
{
    public int AlumnoId { get; set; }
    public int AsignacionMateriaId { get; set; }
    public DateOnly Fecha { get; set; }
    public EstadoAsistencia Estado { get; set; }
    public string? Observacion { get; set; }
}
