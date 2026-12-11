using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Microsoft.EntityFrameworkCore;

namespace Asistencia_DataAccessLayer.Repositories;

public class AsignacionMateriaRepository : Repository<AsignacionMateria>, IAsignacionMateriaRepository {
  public AsignacionMateriaRepository(AsistenciaDbContext context)
      : base(context) {
  }

  // (WHERE) Una asig. es valida si está activa y su docente tambien.
  //ordeno x curso y luego x materia.
  public List<AsignacionMateria> ObtenerActivas() {
    List<AsignacionMateria> asignaciones = _dbSet
        .Include(a => a.Materia)
        .Include(a => a.Docente)
        .Where(a => a.Activo == true && a.Docente.Activo == true)
        .OrderBy(a => a.Curso)
        .ThenBy(a => a.Materia.Nombre)
        .ToList();

    return asignaciones;
  }

  public List<AsignacionMateria> ObtenerActivasPorCurso(AnioCurso curso) {
    List<AsignacionMateria> asignaciones = _dbSet
        .Include(a => a.Materia)
        .Include(a => a.Docente)
        .Where(a => a.Activo == true && a.Docente.Activo == true && a.Curso == curso)
        .OrderBy(a => a.Materia.Nombre)
        .ToList();

    return asignaciones;
  }

  public List<AsignacionMateria> ObtenerActivasPorDocente(int docenteId) {
    return _dbSet
        .Include(a => a.Materia)
        .Include(a => a.Docente)
        .Where(a => a.Activo && a.Docente.Activo && a.DocenteId == docenteId)
        .OrderBy(a => a.Curso)
        .ThenBy(a => a.Materia.Nombre)
        .ToList();
  }

  public AsignacionMateria? ObtenerPorIdConDetalle(int id) {
    AsignacionMateria? asignacion = _dbSet
        .Include(a => a.Materia)
        .Include(a => a.Docente)
        .FirstOrDefault(a => a.Id == id);

    return asignacion;
  }

  // Busca entre todas, activas o no (la combinación es única en toda la tabla)
  public AsignacionMateria? ObtenerPorCombinacion(AnioCurso curso, int materiaId, int docenteId) {
    AsignacionMateria? asignacion = _dbSet
        .Include(a => a.Materia)
        .Include(a => a.Docente)
        .FirstOrDefault(a => a.Curso == curso && a.MateriaId == materiaId && a.DocenteId == docenteId);

    return asignacion;
  }
}