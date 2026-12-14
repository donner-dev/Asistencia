using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/[controller]")]
public class AsignacionesController : ApiControllerBase {
  private readonly IAsignacionMateriaService _asignacionService;

  public AsignacionesController(IAsignacionMateriaService asignacionService) {
    _asignacionService = asignacionService;
  }

  // GET api/asignaciones  o  GET api/asignaciones?curso=3
  [HttpGet]
  public IActionResult ObtenerActivas([FromQuery] int? curso) {
    if (curso == null) {
      List<AsignacionMateriaDto> asignaciones = _asignacionService.ObtenerActivas();
      return Ok(asignaciones);
    }

    ResultadoServicio<List<AsignacionMateriaDto>> resultado =
        _asignacionService.ObtenerActivasPorCurso(curso.Value);

    return Responder(resultado);
  }

  // GET api/asignaciones/5
  [HttpGet("{id:int}")]
  public IActionResult ObtenerPorId(int id) {
    ResultadoServicio<AsignacionMateriaDto> resultado = _asignacionService.ObtenerPorId(id);
    return Responder(resultado);
  }

  // POST api/asignaciones
  [HttpPost]
  public IActionResult Crear([FromBody] AsignacionMateriaGuardarDto dto) {
    ResultadoServicio<AsignacionMateriaDto> resultado = _asignacionService.Crear(dto);

    if (resultado.Tipo != TipoResultado.Ok) {
      return Responder(resultado);
    }

    AsignacionMateriaDto creada = resultado.Dato!;
    return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.Id }, creada);
  }

  // DELETE api/asignaciones/5 (baja lógica)
  [HttpDelete("{id:int}")]
  public IActionResult Eliminar(int id) {
    ResultadoServicio<AsignacionMateriaDto> resultado = _asignacionService.Eliminar(id);
    return Responder(resultado);
  }
}