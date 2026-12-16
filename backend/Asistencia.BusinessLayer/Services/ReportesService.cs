using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_BusinessLayer.Services;

public sealed class ReportesService : IReportesService
{
    private readonly IAsistenciaRepository _asistenciaRepository;

    public ReportesService(IAsistenciaRepository asistenciaRepository) => _asistenciaRepository = asistenciaRepository;

    public ResultadoServicio<ReporteResumenDto> ObtenerResumen(DateOnly? desde, DateOnly? hasta)
    {
        List<AsistenciaDiaria> entradas = _asistenciaRepository.ObtenerTodasLasEntradas()
            .Where(item => (!desde.HasValue || item.Fecha >= desde.Value) && (!hasta.HasValue || item.Fecha <= hasta.Value)).ToList();
        List<AsistenciaClase> clases = _asistenciaRepository.ObtenerTodasLasClases()
            .Where(item => (!desde.HasValue || item.Fecha >= desde.Value) && (!hasta.HasValue || item.Fecha <= hasta.Value)).ToList();
        int inconsistencias = entradas.Count(entrada =>
        {
            IEnumerable<AsistenciaClase> clasesDelDia = clases.Where(clase => clase.AlumnoId == entrada.AlumnoId && clase.Fecha == entrada.Fecha);
            return (entrada.HoraRetiro is not null && clasesDelDia.Any(clase => clase.Estado == EstadoAsistencia.Presente))
                || (entrada.Estado is EstadoAsistencia.Ausente or EstadoAsistencia.AusenteJustificado && clasesDelDia.Any(clase => clase.Estado == EstadoAsistencia.Presente))
                || (entrada.Estado is EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada && clasesDelDia.Any(clase => clase.Estado == EstadoAsistencia.Ausente));
        });
        return ResultadoServicio<ReporteResumenDto>.Correcto(new ReporteResumenDto
        {
            Presentes = entradas.Count(item => item.Estado == EstadoAsistencia.Presente),
            AusentesInjustificados = entradas.Count(item => item.Estado == EstadoAsistencia.Ausente),
            AusentesJustificados = entradas.Count(item => item.Estado == EstadoAsistencia.AusenteJustificado),
            Tardanzas = entradas.Count(item => item.Estado == EstadoAsistencia.Tardanza),
            TardanzasJustificadas = entradas.Count(item => item.Estado == EstadoAsistencia.TardanzaJustificada),
            Retiros = entradas.Count(item => item.HoraRetiro is not null),
            Inconsistencias = inconsistencias,
            InconsistenciasPendientes = inconsistencias,
            InconsistenciasResueltas = 0
        });
    }
}
