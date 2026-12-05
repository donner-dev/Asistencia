using Asistencia_BusinessLayer.Common;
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
}