using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_DataAccessLayer.Repositories;

public class AsistenciaDiariaRepository : Repository<AsistenciaDiaria>, IAsistenciaDiariaRepository {
  public AsistenciaDiariaRepository(AsistenciaDbContext context)
      : base(context) {
  }

  public AsistenciaDiaria? ObtenerPorAlumnoYFecha(int alumnoId, DateOnly fecha) {
    AsistenciaDiaria? registro = _dbSet.FirstOrDefault(a => a.AlumnoId == alumnoId && a.Fecha == fecha);
    return registro;
  }

  // Los registros de un día cuyos alumnos pertenecen a ese curso
  public List<AsistenciaDiaria> ObtenerPorFechaYCurso(DateOnly fecha, AnioCurso curso) {
    List<AsistenciaDiaria> registros = _dbSet
        .Where(a => a.Fecha == fecha && a.Alumno.Curso == curso)
        .ToList();

    return registros;
  }
}