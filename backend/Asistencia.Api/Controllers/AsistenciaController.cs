using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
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

    // ============================================================
    // CAPA 1: Entrada diaria (Preceptor/ADMIN)
    // POST api/asistencia/entrada-diaria
    // ============================================================
    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("entrada-diaria")]
    public IActionResult RegistrarEntradaDiaria([FromBody] RegistrarAsistenciaDto dto)
    {
        int usuarioId = ObtenerUsuarioId();
        
        ResultadoServicio<AsistenciaResponseDto> resultado = 
            _asistenciaService.RegistrarEntradaDiaria(dto, usuarioId);

        if (resultado.Tipo != TipoResultado.Ok)
        {
            return Responder(resultado);
        }

        // HTTP 201 Created
        return CreatedAtAction(
            nameof(RegistrarEntradaDiaria),
            new { id = resultado.Dato!.Id },
            resultado.Dato);
    }

    // ============================================================
    // CAPA 2: Asistencia en el aula (Docente)
    // POST api/asistencia/clase
    // ============================================================
    [Authorize(Roles = "Docente,Admin,Suplente")]
    [HttpPost("clase")]
    public IActionResult RegistrarAsistenciaClase([FromBody] RegistrarAsistenciaDto dto)
    {
        int usuarioId = ObtenerUsuarioId();
        
        ResultadoServicio<AsistenciaResponseDto> resultado = 
            _asistenciaService.RegistrarAsistenciaClase(dto, usuarioId);

        if (resultado.Tipo != TipoResultado.Ok)
        {
            return Responder(resultado);
        }

        // HTTP 201 Created
        return CreatedAtAction(
            nameof(RegistrarAsistenciaClase),
            new { id = resultado.Dato!.Id },
            resultado.Dato);
    }

    // ============================================================
    // Método auxiliar para obtener el ID del usuario logueado
    // ============================================================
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
EOFcat > Asistencia.Api/Controllers/AsistenciaController.cs << 'EOF'
using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Services;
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

    // ============================================================
    // CAPA 1: Entrada diaria (Preceptor/ADMIN)
    // POST api/asistencia/entrada-diaria
    // ============================================================
    [Authorize(Roles = "Admin,Preceptor")]
    [HttpPost("entrada-diaria")]
    public IActionResult RegistrarEntradaDiaria([FromBody] RegistrarAsistenciaDto dto)
    {
        int usuarioId = ObtenerUsuarioId();
        
        ResultadoServicio<AsistenciaResponseDto> resultado = 
            _asistenciaService.RegistrarEntradaDiaria(dto, usuarioId);

        if (resultado.Tipo != TipoResultado.Ok)
        {
            return Responder(resultado);
        }

        // HTTP 201 Created
        return CreatedAtAction(
            nameof(RegistrarEntradaDiaria),
            new { id = resultado.Dato!.Id },
            resultado.Dato);
    }

    // ============================================================
    // CAPA 2: Asistencia en el aula (Docente)
    // POST api/asistencia/clase
    // ============================================================
    [Authorize(Roles = "Docente,Admin,Suplente")]
    [HttpPost("clase")]
    public IActionResult RegistrarAsistenciaClase([FromBody] RegistrarAsistenciaDto dto)
    {
        int usuarioId = ObtenerUsuarioId();
        
        ResultadoServicio<AsistenciaResponseDto> resultado = 
            _asistenciaService.RegistrarAsistenciaClase(dto, usuarioId);

        if (resultado.Tipo != TipoResultado.Ok)
        {
            return Responder(resultado);
        }

        // HTTP 201 Created
        return CreatedAtAction(
            nameof(RegistrarAsistenciaClase),
            new { id = resultado.Dato!.Id },
            resultado.Dato);
    }

    // ============================================================
    // Método auxiliar para obtener el ID del usuario logueado
    // ============================================================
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
