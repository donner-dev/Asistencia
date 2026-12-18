using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class PlanillaClaseDto
{
    public int AsignacionMateriaId { get; set; }
    public DateOnly Fecha { get; set; }
    public List<FilaPlanillaClaseDto> Filas { get; set; } = [];
}

public sealed class InconsistenciaAlumnoDto
{
    public int AsistenciaClaseId { get; set; }
    public int AsignacionMateriaId { get; set; }
    public DateTime AsistenciaClaseModificadoEn { get; set; }
    public DateTime AsistenciaDiariaModificadoEn { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string MateriaNombre { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
}

public sealed class EntradaAlumnoDto
{
    public int AlumnoId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public EstadoAsistencia? Estado { get; set; }
    public TimeOnly? HoraIngreso { get; set; }
    public TimeOnly? HoraRetiro { get; set; }
    public string? MotivoRetiro { get; set; }
    public bool TieneInconsistencia { get; set; }
    public List<string> Inconsistencias { get; set; } = [];
    public List<InconsistenciaAlumnoDto> DetallesInconsistencia { get; set; } = [];
}
