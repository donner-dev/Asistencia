
using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers {
  [Authorize(Roles = "Admin")]
  [ApiController]
  [Route("api/[controller]")]
  public class UsuarioController : ApiControllerBase {
    private readonly IUsuarioService _usuarioService;

    public UsuarioController(IUsuarioService usuarioService) {
      _usuarioService = usuarioService;
    }

    // PUT api/usuarios/5/password
    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> RestablecerPassword(int id, [FromBody] CambiarPasswordDto dto) {
      ResultadoServicio<string> resultado = await _usuarioService.RestablecerPasswordAsync(id, dto);

      if (resultado.Tipo != TipoResultado.Ok) {
        return Responder(resultado);
      }

      return Ok(new { Message = resultado.Dato });
    }
  }
}
