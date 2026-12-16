using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Asistencia_DataAccessLayer.Models {
  public class Docente {

    public int Id { get; set; } //PK
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = null!;
    [Required]
    [MaxLength(100)]
    public string Apellido { get; set; } = null!;
    
    public bool Activo { get; set; } = true; // si no esta activo, no puede loguearse ni hacer nada. pero igual queda en la base de datos para tener registro de sus asistencias pasadas
    public int UsuarioId { get; set; } //FK medio obligatoria no?  nono. pq podes tener registro de un docente pero que no sea un usuario activo. mmm pero igual nunca van a haber bajas fisicas, el usuarioID va a estar, solo que no "activo" y capaz de loginiarse
    public Usuario Usuario { get; set; } = null!; //relacion con usuario. un docente tiene un usuario, un usuario tiene un docente. 1 a 1
    //que otra informacion iria? Legajo? materias que dicta? etc
    //infracciones de transito ahre nqv

  }
  // public record DocenteDto(int DocenteId, int UsuarioId, string Nombre, string Apellido, string Email);
}
