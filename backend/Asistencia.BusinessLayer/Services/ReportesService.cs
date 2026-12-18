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
        Dictionary<(int AlumnoId, DateOnly Fecha), AsistenciaDiaria> entradasPorAlumnoYFecha =
            entradas.ToDictionary(item => (item.AlumnoId, item.Fecha));
        List<InconsistenciaAtendida> atendidas = _asistenciaRepository
            .ObtenerInconsistenciasAtendidas(clases.Select(clase => clase.Id))
            .ToList();
        HashSet<(int AsistenciaClaseId, string Tipo, DateTime ClaseModificada, DateTime EntradaModificada)> versionesAtendidas =
            atendidas.Select(item => (
                item.AsistenciaClaseId,
                item.Tipo,
                item.AsistenciaClaseModificadoEn,
                item.AsistenciaDiariaModificadoEn)).ToHashSet();

        int inconsistenciasPendientes = 0;
        foreach (AsistenciaClase clase in clases)
        {
            if (!entradasPorAlumnoYFecha.TryGetValue((clase.AlumnoId, clase.Fecha), out AsistenciaDiaria? entrada))
                continue;

            string? tipo = ObtenerTipoInconsistencia(entrada, clase);
            if (tipo is not null && !versionesAtendidas.Contains((clase.Id, tipo, clase.ModificadoEn, entrada.ModificadoEn)))
                inconsistenciasPendientes++;
        }

        return ResultadoServicio<ReporteResumenDto>.Correcto(new ReporteResumenDto
        {
            Presentes = entradas.Count(item => item.Estado == EstadoAsistencia.Presente),
            AusentesInjustificados = entradas.Count(item => item.Estado == EstadoAsistencia.Ausente),
            AusentesJustificados = entradas.Count(item => item.Estado == EstadoAsistencia.AusenteJustificado),
            Tardanzas = entradas.Count(item => item.Estado == EstadoAsistencia.Tardanza),
            TardanzasJustificadas = entradas.Count(item => item.Estado == EstadoAsistencia.TardanzaJustificada),
            Retiros = entradas.Count(item => item.HoraRetiro is not null),
            Inconsistencias = inconsistenciasPendientes + atendidas.Count,
            InconsistenciasPendientes = inconsistenciasPendientes,
            InconsistenciasResueltas = atendidas.Count,
            RegistrosDiarios = entradas.Select(item => new ReporteAsistenciaDiariaDto
            {
                RegistroId = item.Id,
                AlumnoId = item.AlumnoId,
                Fecha = item.Fecha,
                Estado = item.Estado,
                HoraIngreso = item.HoraIngreso,
                HoraRetiro = item.HoraRetiro,
                MotivoRetiro = item.MotivoRetiro,
                Observacion = item.Observacion
            }).ToList()
        });
    }

    private static string? ObtenerTipoInconsistencia(AsistenciaDiaria entrada, AsistenciaClase clase)
    {
        if (entrada.HoraRetiro is not null)
            return clase.Estado == EstadoAsistencia.Presente ? TiposInconsistencia.RetiroEntradaPresenteAula : null;

        if (entrada.Estado is EstadoAsistencia.Ausente or EstadoAsistencia.AusenteJustificado
            && clase.Estado == EstadoAsistencia.Presente)
            return TiposInconsistencia.AusenteEntradaPresenteAula;

        if (entrada.Estado is EstadoAsistencia.Presente or EstadoAsistencia.Tardanza or EstadoAsistencia.TardanzaJustificada
            && clase.Estado == EstadoAsistencia.Ausente)
            return TiposInconsistencia.PresenteEntradaAusenteAula;

        return null;
    }
}
