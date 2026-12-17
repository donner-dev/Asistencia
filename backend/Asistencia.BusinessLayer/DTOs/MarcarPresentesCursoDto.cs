namespace Asistencia_BusinessLayer.DTOs;

using Asistencia_DataAccessLayer.Models.enums;

public sealed class MarcarPresentesCursoDto
{
    public AnioCurso Curso { get; set; }
    public DateOnly Fecha { get; set; }
    public string? Observacion { get; set; }
}
