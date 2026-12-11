using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_DataAccessLayer.Repositories;

public interface IAsignacionMateriaRepository : IRepository<AsignacionMateria> {
  List<AsignacionMateria> ObtenerActivas();
  List<AsignacionMateria> ObtenerActivasPorCurso(AnioCurso curso);
  List<AsignacionMateria> ObtenerActivasPorDocente(int docenteId);
  AsignacionMateria? ObtenerPorIdConDetalle(int id);
  AsignacionMateria? ObtenerPorCombinacion(AnioCurso curso, int materiaId, int docenteId);
}