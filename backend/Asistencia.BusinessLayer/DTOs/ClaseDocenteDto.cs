namespace Asistencia_BusinessLayer.DTOs;

public sealed class ClaseDocenteDto
{
    public int AsignacionMateriaId { get; set; }
    public int Curso { get; set; }
    public int MateriaId { get; set; }
    public string MateriaNombre { get; set; } = string.Empty;
}
