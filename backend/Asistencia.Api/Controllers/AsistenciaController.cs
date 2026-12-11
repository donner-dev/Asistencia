using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Asistencia_DataAccessLayer.Models.enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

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

        return CreatedAtAction(
            nameof(RegistrarEntradaDiaria),
            new { id = resultado.Dato!.Id },
            resultado.Dato);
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

    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("retiro")]
    public IActionResult RegistrarRetiro([FromBody] RegistrarRetiroDto dto)
    {
        ResultadoServicio<AsistenciaResponseDto> resultado =
            _asistenciaService.RegistrarRetiro(dto, ObtenerUsuarioId());

        return Responder(resultado);
    }

    [Authorize(Roles = "Admin,Preceptor")]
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

    private int ObtenerUsuarioId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (claim == null || !int.TryParse(claim.Value, out int userId))
        {
            throw new UnauthorizedAccessException("No se pudo identificar al usuario logueado.");
        }
        return userId;
    }
}
