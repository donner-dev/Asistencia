using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {
  //que le voy a devolver al front cuando haga login? el id del usuario, el nombre, el email y el rol
  public record LoginResponseDTO(
    int UsuarioId,
    string Nombre,
    string Apellido,
    string Email,
    string Rol,
    string Token
  );
}
