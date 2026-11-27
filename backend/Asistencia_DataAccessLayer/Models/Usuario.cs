using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
  public class Usuario {
    public int Id { get; set; }
    public string email { get; set; } = "";
    public HashCode passwordHash { get; set; } = new HashCode();

    public enum enumRol {
      Admin,
      Preceptor,

      Docente
    }

  }
}
