using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class GuardarPlanillaClaseDto
{
    public int AsignacionMateriaId { get; set; }
    public DateOnly Fecha { get; set; }
    public List<FilaPlanillaClaseDto> Filas { get; set; } = [];
}

public sealed class FilaPlanillaClaseDto
{
    public int AlumnoId { get; set; }
    public EstadoAsistencia Estado { get; set; }
    public string? Observacion { get; set; }
    public string? Inconsistencia { get; set; }
}
