using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.Services;

public interface IAsistenciaService
{
    ResultadoServicio<AsistenciaResponseDto> RegistrarEntrada(
        RegistrarEntradaDto dto,
        int usuarioId);

    ResultadoServicio<AsistenciaResponseDto> RegistrarRetiro(
        RegistrarRetiroDto dto,
        int usuarioId);

    ResultadoServicio<AsistenciaResponseDto> RegistrarAsistenciaClase(
        RegistrarAsistenciaClaseDto dto,
        int usuarioId);

    ResultadoServicio<PlanillaClaseDto> ObtenerPlanillaClase(
        int asignacionMateriaId,
        DateOnly fecha,
        int usuarioId);

    ResultadoServicio<PlanillaClaseDto> GuardarPlanillaClase(
        GuardarPlanillaClaseDto dto,
        int usuarioId);

    ResultadoServicio<string> ResolverInconsistencia(
        int asistenciaClaseId,
        ResolverInconsistenciaDto dto,
        int usuarioId);

    ResultadoServicio<string> EliminarInconsistencia(
        int asistenciaClaseId,
        EliminarInconsistenciaDto dto,
        int usuarioId);

    ResultadoServicio<List<EntradaAlumnoDto>> ObtenerEntradasCurso(
        AnioCurso curso,
        DateOnly fecha,
        int usuarioId);

    ResultadoServicio<List<AsistenciaResponseDto>> MarcarPresentesCurso(
        MarcarPresentesCursoDto dto,
        int usuarioId);

    ResultadoServicio<List<ClaseDocenteDto>> ObtenerClasesDocente(int usuarioId);

    ResultadoServicio<List<SyncResultadoDto>> SincronizarEntradasDiarias(
        IReadOnlyCollection<EntradaDiariaSyncDto> lotes,
        int usuarioId);

    ResultadoServicio<List<SyncResultadoDto>> SincronizarPlanillasClase(
        IReadOnlyCollection<PlanillaClaseSyncDto> lotes,
        int usuarioId);
}

