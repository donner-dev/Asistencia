using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services;

public interface IReportesService
{
    ResultadoServicio<ReporteResumenDto> ObtenerResumen(DateOnly? desde, DateOnly? hasta);
}
