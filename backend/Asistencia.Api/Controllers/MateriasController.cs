
using Microsoft.AspNetCore.Mvc;

using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Http.HttpResults;

//SOLO GETS. MATERIA NO TIENE CRUD COMO TAL. READ ONLY COMO CURSO.
//NO NOS ALCANZÓ EL PRESUPUESTO PARA CONTEMPLAR CRUD DE MATERIA.  perDON PROFES 



namespace Asistencia_PresentationLayer.Controllers {

  [ApiController] //ola soy un api controller
  [Route("api/[controller]")] //ola te cuento que esta es mi ruta con atributo variable osea soy /api/materias
  public class MateriasController : ControllerBase{
    private readonly IMateriaService _service;

    public MateriasController(IMateriaService service) {
      _service = service;
    }

    [HttpGet] // que pasa cuando recibo un get req para Materias?
    public async Task<ActionResult<List<MateriaDto>>> Get() {

      //una Materia objeto dni + nombre <_ lista de esas materias <-  respuestahttp(esa lista o nada) <- dado como TASK (async)
      // queda PENDIENTE -> resultado HTTP -> dame una lista o nada -> de DTOs
      return Ok(await _service.ObtenerTodas());
    }


    [HttpGet("{id}")] //GET ID   =  le sumas el "{id}" al url en realidad
    public async Task<ActionResult<MateriaDto>> GetPorId(int id) {
      var materia = await _service.ObtenerPorId(id);
      //"che service cuchame traeme el dto ete por id"
      //y luego el service dice "che repo cuchame traeme el coso este que l otengo que hacer DTO porque controller me ta pidiendo"
      //y luego el repo dice "uy como me hinchan las bolas"
      //y luevo va a pedirle el DbSet a AsistenciaDbContext que hace solicitud a Postgre
      //Y postgre solo dice "ok " porque es un capo

      if (materia == null) return NotFound();

      return Ok(materia);  //y ete le dice al browser "ok capo aca tenes tu materia, saludos"
    }



  }
}
