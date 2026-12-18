using System.ComponentModel.DataAnnotations;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class EliminarInconsistenciaDto
{
    [Required, StringLength(80)]
    public string Tipo { get; set; } = string.Empty;
}
