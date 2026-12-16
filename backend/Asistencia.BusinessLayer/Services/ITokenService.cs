using Asistencia_DataAccessLayer.Models;

namespace Asistencia_BusinessLayer.Services {
  public interface ITokenService {
    string GenerarToken(Usuario usuario, IEnumerable<string> roles);
  }
}
