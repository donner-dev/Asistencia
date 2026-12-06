using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_DataAccessLayer.Repositories
{
    public interface IAsistenciaRepository
    {
        // Para anti-duplicados en entrada diaria
        AsistenciaDiaria? ObtenerEntradaPorAlumnoYFecha(int alumnoId, DateOnly fecha);
        
        // Para anti-duplicados en asistencia de clase
        AsistenciaClase? ObtenerClasePorAlumnoMateriaYFecha(int alumnoId, int asignacionMateriaId, DateOnly fecha);
        
        // Para el dashboard del preceptor (lista de alumnos de un curso)
        List<Alumno> ObtenerAlumnosActivosPorCurso(AnioCurso curso);
        
        // Registrar nuevos
        void RegistrarEntrada(AsistenciaDiaria asistencia);
        void RegistrarClase(AsistenciaClase asistencia);
        
        // Guardar cambios
        void Guardar();
    }
}
