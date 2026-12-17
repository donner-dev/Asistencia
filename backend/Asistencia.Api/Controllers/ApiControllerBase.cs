using Asistencia_BusinessLayer.Common;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers;
//traduce lo de ResultadoService a la capa del controller
public abstract class ApiControllerBase : ControllerBase {
  protected IActionResult Responder<T>(ResultadoServicio<T> resultado) {
    if (resultado.Tipo == TipoResultado.Ok) {
      return Ok(resultado.Dato);
    }

    if (resultado.Tipo == TipoResultado.NoEncontrado) {
      return NotFound(new { Message = resultado.Mensaje });
    }

    if (resultado.Tipo == TipoResultado.Conflicto) {
      return Conflict(new { Message = resultado.Mensaje });
    }

    return BadRequest(new { Message = resultado.Mensaje });
  }


  //Id Usuario de quien hace el pedido (de lo q sea). Se toma del token 
  protected int ObtenerUsuarioId() {
    Claim? claim = User.FindFirst("sub");
    if (claim == null) { return 0; }
    int usuarioId = int.Parse(claim.Value);
    return usuarioId;
  }

}