using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;

namespace Asistencia_BusinessLayer.Services {
  public class AuthService : IAuthService {
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;
    private readonly ITokenService _tokenService;

    public AuthService(
        UserManager<Usuario> userManager,
        SignInManager<Usuario> signInManager,
        ITokenService tokenService) {
      _userManager = userManager;
      _signInManager = signInManager;
      _tokenService = tokenService;
    }

    public async Task<LoginResponseDTO?> LoginAsync(LoginDTO request) {
      string email = request.Email.Trim();
      Usuario? usuario = await _userManager.FindByEmailAsync(email);

      if (usuario is null || !usuario.Activo)
        return null;

      SignInResult resultado = await _signInManager.CheckPasswordSignInAsync(
          usuario, request.Password, lockoutOnFailure: false);
      if (!resultado.Succeeded)
        return null;

      IList<string> roles = await _userManager.GetRolesAsync(usuario);
      string? rol = roles.FirstOrDefault();
      if (rol is null)
        throw new InvalidOperationException($"El usuario {usuario.Id} no tiene un rol asignado.");

      string token = _tokenService.GenerarToken(usuario, roles);
      return new LoginResponseDTO(
          usuario.Id,
          usuario.Nombre,
          usuario.Apellido,
          usuario.Email ?? "",
          rol,
          token);
    }
  }
}
