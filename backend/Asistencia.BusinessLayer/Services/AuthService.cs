using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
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

    public async Task<LoginResponseDTO?> GetProfileAsync(int usuarioId) {
      Usuario? usuario = await _userManager.FindByIdAsync(usuarioId.ToString());
      if (usuario is null || !usuario.Activo)
        return null;

      IList<string> roles = await _userManager.GetRolesAsync(usuario);
      string? rol = roles.FirstOrDefault();
      if (rol is null)
        throw new InvalidOperationException($"El usuario {usuario.Id} no tiene un rol asignado.");

      return new LoginResponseDTO(
          usuario.Id,
          usuario.Nombre,
          usuario.Apellido,
          usuario.Email ?? "",
          rol,
          string.Empty);
    }

    public async Task<IdentityResult> RegisterAsync(RegisterDTO request) {
      string email = request.Email.Trim().ToLowerInvariant();
      if (await _userManager.FindByEmailAsync(email) is not null) {
        return IdentityResult.Failed(new IdentityError {
          Code = "DuplicateEmail",
          Description = "Ya existe un usuario con ese email."
        });
      }

      Usuario usuario = new() {
        UserName = email,
        Email = email,
        Nombre = request.Nombre.Trim(),
        Apellido = request.Apellido.Trim(),
        Activo = true
      };
      IdentityResult createResult = await _userManager.CreateAsync(usuario, request.Password);
      if (!createResult.Succeeded)
        return createResult;

      string rol = RolUsuario.Docente.ToString();
      IdentityResult roleResult = await _userManager.AddToRoleAsync(usuario, rol);
      if (!roleResult.Succeeded) {
        IdentityResult deleteResult = await _userManager.DeleteAsync(usuario);
        if (!deleteResult.Succeeded) {
          throw new InvalidOperationException(
              $"No se pudo asignar el rol {rol} ni eliminar el usuario creado: {string.Join(" ", deleteResult.Errors.Select(error => error.Description))}");
        }

        throw new InvalidOperationException(
            $"No se pudo asignar el rol {rol}: {string.Join(" ", roleResult.Errors.Select(error => error.Description))}");
      }

      return IdentityResult.Success;
    }
  }
}
