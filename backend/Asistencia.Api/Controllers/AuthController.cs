using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
  private readonly IAuthService _authService;
  private readonly SameSiteMode _cookieSameSite;

  public AuthController(IAuthService authService, IConfiguration configuration) {
    _authService = authService;
    _cookieSameSite = Enum.Parse<SameSiteMode>(configuration["Auth:CookieSameSite"]!, ignoreCase: true);
  }

  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginDTO request) {
    if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password)) {
      return BadRequest(new { Message = "El email y la contraseña son obligatorios" });
    }

    LoginResponseDTO? respuesta = await _authService.LoginAsync(request);
    if (respuesta is null) {
      return Unauthorized(new { Message = "Email o contraseña incorrectos" });
    }

    DateTimeOffset expiresAt = new JwtSecurityTokenHandler().ReadJwtToken(respuesta.Token).ValidTo;
    Response.Cookies.Append("access_token", respuesta.Token, new CookieOptions {
      HttpOnly = true,
      Secure = true,
      Path = "/",
      Expires = expiresAt,
      SameSite = _cookieSameSite
    });

    return Ok(respuesta);
  }

  [AllowAnonymous]
  [HttpPost("logout")]
  public IActionResult Logout() {
    Response.Cookies.Delete("access_token", new CookieOptions {
      HttpOnly = true,
      Secure = true,
      Path = "/",
      SameSite = _cookieSameSite
    });
    return NoContent();
  }

  [Authorize]
  [HttpGet("me")]
  public async Task<IActionResult> Me() {
    if (!int.TryParse(User.FindFirst("sub")?.Value, out int usuarioId)) {
      return Unauthorized();
    }

    string? nombre = User.FindFirst("given_name")?.Value ?? User.FindFirst(ClaimTypes.GivenName)?.Value;
    string? apellido = User.FindFirst("family_name")?.Value ?? User.FindFirst(ClaimTypes.Surname)?.Value;
    string? email = User.FindFirst("email")?.Value;
    string? rol = User.FindFirst("role")?.Value ?? User.FindFirst(ClaimTypes.Role)?.Value;
    nombre = string.IsNullOrWhiteSpace(nombre) ? null : nombre;
    apellido = string.IsNullOrWhiteSpace(apellido) ? null : apellido;
    email = string.IsNullOrWhiteSpace(email) ? null : email;
    rol = string.IsNullOrWhiteSpace(rol) ? null : rol;
    LoginResponseDTO? perfil = null;

    if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido)
        || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(rol)) {
      perfil = await _authService.GetProfileAsync(usuarioId);
      if (perfil is null) {
        return Unauthorized();
      }
    }

    return Ok(new LoginResponseDTO(
        usuarioId,
        nombre ?? perfil!.Nombre,
        apellido ?? perfil!.Apellido,
        email ?? perfil!.Email,
        rol ?? perfil!.Rol,
        string.Empty));
  }

  [AllowAnonymous]
  [HttpPost("register")]
  public async Task<IActionResult> Register([FromBody] RegisterDTO request) {
    IdentityResult result = await _authService.RegisterAsync(request);
    if (result.Succeeded) {
      return StatusCode(StatusCodes.Status201Created);
    }

    if (result.Errors.Any(error => error.Code is "DuplicateEmail" or "DuplicateUserName")) {
      return Conflict(new { Message = "Ya existe un usuario con ese email." });
    }

    foreach (IdentityError error in result.Errors) {
      string field = error.Code.StartsWith("Password", StringComparison.OrdinalIgnoreCase) ? "Password" : "Email";
      ModelState.AddModelError(field, error.Description);
    }
    return ValidationProblem(ModelState);
  }

  [Authorize]
  [HttpGet("perfil")]
  public IActionResult Perfil() {
    string? usuarioId = User.FindFirst("sub")?.Value;
    string? email = User.FindFirst("email")?.Value;
    string? rol = User.FindFirst("role")?.Value;
    return Ok(new { UsuarioId = usuarioId, Email = email, Rol = rol });
  }

  [Authorize(Roles = "Admin")]
  [HttpGet("solo-admin")]
  public IActionResult SoloAdmin() {
    return Ok(new { Message = "Acceso permitido: tenés rol Admin" });
  }
}
