using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Asistencia_BusinessLayer.Services;
using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;


namespace Asistencia_PresentationLayer.Controllers {
  [Authorize(Roles ="Admin")]  //que todo esto dentro del controller solo lo pueda hacer el admin
  //revisar si estan bien puestos estas restricciones en los otros controllers
  [ApiController] //hola soy un api controller osea un controller que controllea apis 
  [Route("api/[controller]")] //api/docentes of cors
  public class DocentesController : ApiControllerBase {
    private readonly IDocenteService _docenteService;
    public DocentesController(IDocenteService docenteService) {
      _docenteService = docenteService;
    }

    // GET api/docentes
    [HttpGet]
    public IActionResult ObtenerActivos() {
      List<DocenteDto> docentes = _docenteService.ObtenerActivos();
      return Ok(docentes);
    }

    // GET api/docentes/5
    [HttpGet("{id:int}")]
    public IActionResult ObtenerPorId(int id) {
      ResultadoServicio<DocenteDto> resultado = _docenteService.ObtenerPorId(id);
      return Responder(resultado);
    }

    // POST api/docentes
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] DocenteGuardarDTO dto) {
      ResultadoServicio<DocenteDto> resultado = await _docenteService.Crear(dto);

      if (resultado.Tipo != TipoResultado.Ok) {
        return Responder(resultado);
      }

      DocenteDto creado = resultado.Dato!;
      return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    // PUT api/docentes/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] DocenteGuardarDTO dto) {
      ResultadoServicio<DocenteDto> resultado = await _docenteService.Actualizar(id, dto);
      return Responder(resultado);
    }

    // DELETE api/docentes/5 (baja lógica del docente y de su usuario)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id) {
      ResultadoServicio<DocenteDto> resultado = await _docenteService.Eliminar(id);
      return Responder(resultado);
    }
  }

}

