using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services {
  public interface IAuthService {
    Task<LoginResponseDTO?> LoginAsync(LoginDTO request);
  }
}
