using Asistencia_DataAccessLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.Services {
  public interface ITokenService {
    string GenerarToken(Usuario usuario);
  }
}
