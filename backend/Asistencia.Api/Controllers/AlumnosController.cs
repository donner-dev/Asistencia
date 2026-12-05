using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlumnosController : ApiControllerBase {
  private readonly IAlumnoService _alumnoService;

  public AlumnosController(IAlumnoService alumnoService) {
    _alumnoService = alumnoService;
  }

  // GET api/alumnos  o  GET api/alumnos?curso=3
  //si yo soy usuario docente de curso 3, no deberia poder ver los alumnos de curso 3?
  //o eso lo vamos a manejar por otro lado? mmmmm
  [Authorize(Roles = "Admin,Preceptor")]
  [HttpGet]
  public IActionResult ObtenerActivos([FromQuery] int? curso) {
    if (curso == null) {
      List<AlumnoDto> alumnos = _alumnoService.ObtenerActivos();
      return Ok(alumnos);
    }

    ResultadoServicio<List<AlumnoDto>> resultado = _alumnoService.ObtenerActivosPorCurso(curso.Value);
    return Responder(resultado);
  }

  // GET api/alumnos/5
  [Authorize(Roles = "Admin,Preceptor")]
  [HttpGet("{id:int}")]
  public IActionResult ObtenerPorId(int id) {
    ResultadoServicio<AlumnoDto> resultado = _alumnoService.ObtenerPorId(id);
    return Responder(resultado);
  }

  // GET api/alumnos/dni/45123456
  [Authorize(Roles = "Admin,Preceptor")]
  [HttpGet("dni/{dni:int}")]
  public IActionResult ObtenerPorDni(int dni) {
    ResultadoServicio<AlumnoDto> resultado = _alumnoService.ObtenerPorDni(dni);
    return Responder(resultado);
  }

  // POST api/alumnos
  [Authorize(Roles = "Admin")]
  [HttpPost]
  public IActionResult Crear([FromBody] AlumnoGuardarDto dto) {
    ResultadoServicio<AlumnoDto> resultado = _alumnoService.Crear(dto);

    if (resultado.Tipo != TipoResultado.Ok) {
      return Responder(resultado);
    }

    AlumnoDto creado = resultado.Dato!;
    return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.AlumnoId }, creado);
  }

  // PUT api/alumnos/5
  [Authorize(Roles = "Admin")]
  [HttpPut("{id:int}")]
  public IActionResult Actualizar(int id, [FromBody] AlumnoGuardarDto dto) {
    ResultadoServicio<AlumnoDto> resultado = _alumnoService.Actualizar(id, dto);
    return Responder(resultado);
  }

  // DELETE api/alumnos/5  (baja lógica)
  [Authorize(Roles = "Admin")]
  [HttpDelete("{id:int}")]
  public IActionResult Eliminar(int id) {
    ResultadoServicio<AlumnoDto> resultado = _alumnoService.Eliminar(id);
    return Responder(resultado);
  }
}