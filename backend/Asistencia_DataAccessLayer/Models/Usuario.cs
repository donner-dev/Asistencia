using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
  public class Usuario {
    public int Id { get; set; }
    //vamo a respetar convenciones asi entendemos bien. y ef core tambien entiende bien.
    public string Email { get; set; } = "";

    public string Nombre { get; set; } = "";
    public string Apellido { get; set; } = "";
    public bool Activo { get; set; } = true;

    public string PasswordHash { get; set; } = "";

    public RolUsuario Rol { get; set; }

  }
}
