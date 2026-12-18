using Microsoft.EntityFrameworkCore;
using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_DataAccessLayer.Repositories
{
    public class AsistenciaRepository : IAsistenciaRepository
    {
        private readonly AsistenciaDbContext _context;

        public AsistenciaRepository(AsistenciaDbContext context)
        {
            _context = context;
        }

        public AsistenciaDiaria? ObtenerEntradaPorAlumnoYFecha(int alumnoId, DateOnly fecha)
        {
            return _context.AsistenciasDiarias
                .FirstOrDefault(a => a.AlumnoId == alumnoId && a.Fecha == fecha);
        }

        public AsistenciaClase? ObtenerClasePorAlumnoMateriaYFecha(int alumnoId, int asignacionMateriaId, DateOnly fecha)
        {
            return _context.AsistenciasClases
                .FirstOrDefault(a => a.AlumnoId == alumnoId 
                                  && a.AsignacionMateriaId == asignacionMateriaId 
                                  && a.Fecha == fecha);
        }

        public AsistenciaClase? ObtenerClasePorId(int asistenciaClaseId) =>
            _context.AsistenciasClases.FirstOrDefault(a => a.Id == asistenciaClaseId);

        public AsistenciaDiaria? ObtenerEntradaPorSyncUUID(Guid syncUUID)
        {
            return _context.AsistenciasDiarias.FirstOrDefault(a => a.SyncUUID == syncUUID);
        }

        public AsistenciaClase? ObtenerClasePorSyncUUID(Guid syncUUID)
        {
            return _context.AsistenciasClases.FirstOrDefault(a => a.SyncUUID == syncUUID);
        }


        public List<AsistenciaDiaria> ObtenerEntradasPorAlumnosYFecha(IEnumerable<int> alumnoIds, DateOnly fecha)
        {
            return _context.AsistenciasDiarias
                .Where(a => alumnoIds.Contains(a.AlumnoId) && a.Fecha == fecha)
                .ToList();
        }

        public List<AsistenciaDiaria> ObtenerTodasLasEntradas() =>
            _context.AsistenciasDiarias.AsNoTracking().ToList();

        public List<AsistenciaClase> ObtenerTodasLasClases() =>
            _context.AsistenciasClases.AsNoTracking().ToList();

        public List<AsistenciaClase> ObtenerClasesPorAsignacionYFecha(int asignacionMateriaId, DateOnly fecha)
        {
            return _context.AsistenciasClases
                .Where(a => a.AsignacionMateriaId == asignacionMateriaId && a.Fecha == fecha)
                .ToList();
        }

        public List<AsistenciaClase> ObtenerClasesPorAlumnosYFecha(IEnumerable<int> alumnoIds, DateOnly fecha)
        {
            return _context.AsistenciasClases
                .Where(a => alumnoIds.Contains(a.AlumnoId) && a.Fecha == fecha)
                .ToList();
        }

        public List<InconsistenciaAtendida> ObtenerInconsistenciasAtendidas(IEnumerable<int> asistenciaClaseIds) =>
            _context.InconsistenciasAtendidas
                .Where(a => asistenciaClaseIds.Contains(a.AsistenciaClaseId))
                .ToList();

        public List<Alumno> ObtenerAlumnosActivosPorCurso(AnioCurso curso)
        {
            return _context.Alumnos
                .Where(a => a.Curso == curso && a.Activo)
                .ToList();
        }

        public void RegistrarEntrada(AsistenciaDiaria asistencia)
        {
            _context.AsistenciasDiarias.Add(asistencia);
        }

        public void RegistrarClase(AsistenciaClase asistencia)
        {
            _context.AsistenciasClases.Add(asistencia);
        }

        public void RegistrarInconsistenciaAtendida(InconsistenciaAtendida inconsistencia)
        {
            _context.InconsistenciasAtendidas.Add(inconsistencia);
        }

        public void Descartar(RegistroAsistencia asistencia)
        {
            _context.Entry(asistencia).State = EntityState.Detached;
        }

        public void Guardar()
        {
            _context.SaveChanges();
        }
    }
}
