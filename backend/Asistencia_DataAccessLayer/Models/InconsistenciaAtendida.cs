using System.ComponentModel.DataAnnotations;

namespace Asistencia_DataAccessLayer.Models;

public sealed class InconsistenciaAtendida
{
    public int Id { get; set; }
    public int AsistenciaClaseId { get; set; }
    public AsistenciaClase AsistenciaClase { get; set; } = null!;
    [MaxLength(80)]
    public string Tipo { get; set; } = string.Empty;
    public DateTime AsistenciaClaseModificadoEn { get; set; }
    public DateTime AsistenciaDiariaModificadoEn { get; set; }
    [MaxLength(40)]
    public string Accion { get; set; } = string.Empty;
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public DateTime AtendidaEn { get; set; }
}
