using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Asistencia_PresentationLayer.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Preceptor")]
public sealed class ReportesController : ApiControllerBase
{
    private readonly IReportesService _reportesService;

    public ReportesController(IReportesService reportesService)
    {
        _reportesService = reportesService;
    }

    [HttpGet("resumen")]
    public IActionResult ObtenerResumen([FromQuery] DateOnly? desde, [FromQuery] DateOnly? hasta)
    {
        ResultadoServicio<ReporteResumenDto> resultado = _reportesService.ObtenerResumen(desde, hasta);
        return Responder(resultado);
    }
}
