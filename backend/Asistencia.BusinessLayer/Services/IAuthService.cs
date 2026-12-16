using Asistencia_BusinessLayer.DTOs;
using Microsoft.AspNetCore.Identity;

namespace Asistencia_BusinessLayer.Services {
  public interface IAuthService {
    Task<LoginResponseDTO?> LoginAsync(LoginDTO request);
    Task<LoginResponseDTO?> GetProfileAsync(int usuarioId);
    Task<IdentityResult> RegisterAsync(RegisterDTO request);
  }
}
