using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace Asistencia_PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
  private readonly IAuthService _authService;

  public AuthController(IAuthService authService) {
    _authService = authService;
  }

  // POST api/auth/login

  //solo post, que pasa si lo ubica, y que pasa si no
  [HttpPost("login")]
  public async Task<IActionResult> Login([FromBody] LoginDTO request) {
    if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password)) {
      return BadRequest(new { Message = "El email y la contraseña son obligatorios" });
    }

    LoginResponseDTO? respuesta = await _authService.LoginAsync(request);

    if (respuesta == null) {
      return Unauthorized(new { Message = "Email o contraseña incorrectos" });
    }

    return Ok(respuesta);
  }

  // GET api/auth/perfil (cualquier usuario con sesión iniciada)
  [Authorize]
  [HttpGet("perfil")]
  public IActionResult Perfil() {
    string usuarioId = User.FindFirst("sub")!.Value;
    string email = User.FindFirst("email")!.Value;
    string rol = User.FindFirst("role")!.Value;

    return Ok(new { UsuarioId = usuarioId, Email = email, Rol = rol });
  }

  // GET api/auth/solo-admin (solo rol Admin)
  [Authorize(Roles = "Admin")]
  [HttpGet("solo-admin")]
  public IActionResult SoloAdmin() {
    return Ok(new { Message = "Acceso permitido: tenés rol Admin" });
  }



}