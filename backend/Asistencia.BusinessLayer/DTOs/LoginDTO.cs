using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {
  public record LoginDTO(
    string Email,
    string Password
  );
}
