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

        public void Guardar()
        {
            _context.SaveChanges();
        }
    }
}
EOFcat > Asistencia_DataAccessLayer/Repositories/AsistenciaRepository.cs << 'EOF'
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

        public void Guardar()
        {
            _context.SaveChanges();
        }
    }
}
