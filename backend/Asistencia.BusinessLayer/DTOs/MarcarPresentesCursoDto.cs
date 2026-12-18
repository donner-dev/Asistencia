using System.ComponentModel.DataAnnotations;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class MarcarPresentesCursoDto
{
    public AnioCurso Curso { get; set; }
    public DateOnly Fecha { get; set; }
    [StringLength(1000)]
    public string? Observacion { get; set; }
}
