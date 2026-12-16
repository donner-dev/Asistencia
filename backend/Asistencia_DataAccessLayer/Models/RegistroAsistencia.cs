using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models.enums;
using System.ComponentModel.DataAnnotations; // Necesario para [Key]


namespace Asistencia_DataAccessLayer.Models {
  public class RegistroAsistencia {
    [Key]
    public int Id { get; set; }

    public int AlumnoId { get; set; }
    public Alumno Alumno { get; set; } = null!;

    public DateOnly Fecha { get; set; }
    public EstadoAsistencia Estado { get; set; }
    [MaxLength(1000)]
    public string? Observacion { get; set; }

    public int CargadoPorUsuarioId { get; set; }
    public Usuario CargadoPorUsuario { get; set; } = null!;
    public DateTime CreadoEn { get;set; }
    public DateTime ModificadoEn { get; set; }
    public Guid? SyncUUID { get; set; }

    // UUID persistido para que repetir una operación tenga resultado idempotente.


  }
}
