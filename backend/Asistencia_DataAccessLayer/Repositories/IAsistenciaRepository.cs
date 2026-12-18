using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_DataAccessLayer.Repositories
{
    public interface IAsistenciaRepository
    {
        // anti-duplicados en entrada diaria
        AsistenciaDiaria? ObtenerEntradaPorAlumnoYFecha(int alumnoId, DateOnly fecha);
        
        //anti-duplicados en asistencia de clase
        AsistenciaClase? ObtenerClasePorAlumnoMateriaYFecha(int alumnoId, int asignacionMateriaId, DateOnly fecha);
        AsistenciaClase? ObtenerClasePorId(int asistenciaClaseId);

        AsistenciaDiaria? ObtenerEntradaPorSyncUUID(Guid syncUUID);
        AsistenciaClase? ObtenerClasePorSyncUUID(Guid syncUUID);


        List<AsistenciaDiaria> ObtenerEntradasPorAlumnosYFecha(IEnumerable<int> alumnoIds, DateOnly fecha);

        List<AsistenciaClase> ObtenerClasesPorAsignacionYFecha(int asignacionMateriaId, DateOnly fecha);
        List<AsistenciaClase> ObtenerClasesPorAlumnosYFecha(IEnumerable<int> alumnoIds, DateOnly fecha);
        List<InconsistenciaAtendida> ObtenerInconsistenciasAtendidas(IEnumerable<int> asistenciaClaseIds);
        List<AsistenciaDiaria> ObtenerTodasLasEntradas();
        List<AsistenciaClase> ObtenerTodasLasClases();

        // Para el dashboard del preceptor
        List<Alumno> ObtenerAlumnosActivosPorCurso(AnioCurso curso);
        
        // Registrar nuevos
        void RegistrarEntrada(AsistenciaDiaria asistencia);
        void RegistrarClase(AsistenciaClase asistencia);
        void RegistrarInconsistenciaAtendida(InconsistenciaAtendida inconsistencia);
        void Descartar(RegistroAsistencia asistencia);


        void Guardar();       // Guardar cambios
  }
}
