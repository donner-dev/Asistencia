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

        List<AsistenciaDiaria> ObtenerEntradasPorAlumnosYFecha(IEnumerable<int> alumnoIds, DateOnly fecha);

        List<AsistenciaClase> ObtenerClasesPorAsignacionYFecha(int asignacionMateriaId, DateOnly fecha);
        
        // Para el dashboard del prece
        List<Alumno> ObtenerAlumnosActivosPorCurso(AnioCurso curso);
        
        // Registrar nuevos
        void RegistrarEntrada(AsistenciaDiaria asistencia);
        void RegistrarClase(AsistenciaClase asistencia);
        
 
        void Guardar();       // Guardar cambios
  }
}
