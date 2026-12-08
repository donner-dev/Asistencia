using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
  public class Docente {

    public int Id { get; set; } //PK
    public string Nombre { get; set; } = null!;
    public string Apellido { get; set; } = null!;
    public string Email { get; set; } = null!;

    public int UsuarioId { get; set; } //FK medio obligatoria no?  nono. pq podes tener registro de un docente pero que no sea un usuario activo. mmm pero igual nunca van a haber bajas fisicas, el usuarioID va a estar, solo que no "activo" y capaz de loginiarse

    //que otra informacion iria? Legajo? materias que dicta? etc
    //infracciones de transito ahre nqv

  }
}
