using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_DataAccessLayer.Repositories;

public interface IAsistenciaDiariaRepository : IRepository<AsistenciaDiaria> {
  AsistenciaDiaria? ObtenerPorAlumnoYFecha(int alumnoId, DateOnly fecha);
  List<AsistenciaDiaria> ObtenerPorFechaYCurso(DateOnly fecha, AnioCurso curso);
}