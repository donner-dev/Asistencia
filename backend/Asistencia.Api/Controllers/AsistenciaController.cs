using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Asistencia_DataAccessLayer.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistenciaController : ApiControllerBase
{
    private readonly IAsistenciaService _asistenciaService;

    public AsistenciaController(IAsistenciaService asistenciaService)
    {
        _asistenciaService = asistenciaService;
    }

    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("entrada-diaria")]
    public IActionResult RegistrarEntradaDiaria([FromBody] RegistrarEntradaDto dto)
    {
        int usuarioId = ObtenerUsuarioId();
        
        ResultadoServicio<AsistenciaResponseDto> resultado = 
            _asistenciaService.RegistrarEntrada(dto, usuarioId);

        if (resultado.Tipo != TipoResultado.Ok)
        {
            return Responder(resultado);
        }

        return Ok(resultado.Dato);
    }

    [Authorize(Roles = "Docente,Admin")]
    [HttpPost("clase")]
    public IActionResult RegistrarAsistenciaClase([FromBody] RegistrarAsistenciaClaseDto dto)
    {
        int usuarioId = ObtenerUsuarioId();
        
        ResultadoServicio<AsistenciaResponseDto> resultado = 
            _asistenciaService.RegistrarAsistenciaClase(dto, usuarioId);

        if (resultado.Tipo != TipoResultado.Ok)
        {
            return Responder(resultado);
        }

        return CreatedAtAction(
            nameof(RegistrarAsistenciaClase),
            new { id = resultado.Dato!.Id },
            resultado.Dato);
    }

    [Authorize(Roles = "Preceptor")]
    [HttpPost("retiro")]
    public IActionResult RegistrarRetiro([FromBody] RegistrarRetiroDto dto)
    {
        ResultadoServicio<AsistenciaResponseDto> resultado =
            _asistenciaService.RegistrarRetiro(dto, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("inconsistencias/{asistenciaClaseId:int}/resolver")]
    public IActionResult ResolverInconsistencia(int asistenciaClaseId, [FromBody] ResolverInconsistenciaDto dto)
    {
        ResultadoServicio<string> resultado =
            _asistenciaService.ResolverInconsistencia(asistenciaClaseId, dto, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("inconsistencias/{asistenciaClaseId:int}/eliminar")]
    public IActionResult EliminarInconsistencia(int asistenciaClaseId, [FromBody] EliminarInconsistenciaDto dto)
    {
        ResultadoServicio<string> resultado =
            _asistenciaService.EliminarInconsistencia(asistenciaClaseId, dto, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Admin,Preceptor,Docente")]
    [HttpGet("entradas-curso")]
    public IActionResult ObtenerEntradasCurso([FromQuery] AnioCurso curso, [FromQuery] DateOnly fecha)
    {
        ResultadoServicio<List<EntradaAlumnoDto>> resultado =
            _asistenciaService.ObtenerEntradasCurso(curso, fecha, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("marcar-presentes")]
    public IActionResult MarcarPresentesCurso([FromBody] MarcarPresentesCursoDto dto)
    {
        ResultadoServicio<List<AsistenciaResponseDto>> resultado =
            _asistenciaService.MarcarPresentesCurso(dto, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Docente,Admin")]
    [HttpGet("planilla-clase/{asignacionMateriaId:int}")]
    public IActionResult ObtenerPlanillaClase(int asignacionMateriaId, [FromQuery] DateOnly fecha)
    {
        ResultadoServicio<PlanillaClaseDto> resultado =
            _asistenciaService.ObtenerPlanillaClase(asignacionMateriaId, fecha, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Docente,Admin")]
    [HttpPut("planilla-clase")]
    public IActionResult GuardarPlanillaClase([FromBody] GuardarPlanillaClaseDto dto)
    {
        ResultadoServicio<PlanillaClaseDto> resultado =
            _asistenciaService.GuardarPlanillaClase(dto, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("sync/entradas-diarias")]
    public IActionResult SincronizarEntradasDiarias([FromBody] List<EntradaDiariaSyncDto>? lote)
    {
        if (lote is null)
        {
            return BadRequest(new { Message = "El cuerpo debe ser una lista de operaciones." });
        }

        ResultadoServicio<List<SyncResultadoDto>> resultado =
            _asistenciaService.SincronizarEntradasDiarias(lote, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Docente,Admin")]
    [HttpPost("sync/planillas-clase")]
    public IActionResult SincronizarPlanillasClase([FromBody] List<PlanillaClaseSyncDto>? lote)
    {
        if (lote is null)
        {
            return BadRequest(new { Message = "El cuerpo debe ser una lista de operaciones." });
        }

        ResultadoServicio<List<SyncResultadoDto>> resultado =
            _asistenciaService.SincronizarPlanillasClase(lote, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Docente,Admin")]
    [HttpGet("mis-clases")]
    public IActionResult ObtenerClasesDocente()

    {
        ResultadoServicio<List<ClaseDocenteDto>> resultado =
            _asistenciaService.ObtenerClasesDocente(ObtenerUsuarioId());

        return Responder(resultado);
    }

   
}
