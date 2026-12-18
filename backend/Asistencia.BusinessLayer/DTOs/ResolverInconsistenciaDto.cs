using System.ComponentModel.DataAnnotations;

namespace Asistencia_BusinessLayer.DTOs;

public sealed class ResolverInconsistenciaDto
{
    [Required, StringLength(80)]
    public string Tipo { get; set; } = string.Empty;
    [Required, StringLength(40)]
    public string Accion { get; set; } = string.Empty;
    [StringLength(500)]
    public string? Observacion { get; set; }
}

public static class TiposInconsistencia
{
    public const string AusenteEntradaPresenteAula = "AusenteEntradaPresenteAula";
    public const string PresenteEntradaAusenteAula = "PresenteEntradaAusenteAula";
    public const string RetiroEntradaPresenteAula = "RetiroEntradaPresenteAula";
}
