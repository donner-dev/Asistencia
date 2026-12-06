using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Data;

namespace Asistencia_DataAccessLayer.Repositories {
  public class AlumnoRepository : Repository<Alumno>,  IAlumnoRepository{

    public AlumnoRepository(AsistenciaDbContext context) : base(context) { }


    //busca todos los alumnos, activos y no activos (DNI unique)

    public Alumno? ObtenerPorDni(int dni) {
      return _dbSet.FirstOrDefault(a => a.Dni == dni);
    }

    //todo lo pibe del colegio
    public List<Alumno> ObtenerActivos() {
      //WHERE "Activo" = ture ORDER BY Apeshido , Nombre
      
      List<Alumno> alumnos = _dbSet
        .Where(a=> a.Activo == true)
        .OrderBy(a => a.Apellido)
        .ThenBy(a => a.Nombre)
        .ToList();

      return alumnos;
      
    }
    //todo lo pibe de 6to
    public List<Alumno> ObtenerActivosPorCurso(AnioCurso curso) {
      List<Alumno> alumnos = _dbSet
        .Where(a => a.Activo == true && a.Curso == curso)
        .OrderBy(a => a.Apellido)
        .ThenBy(a => a.Nombre)
        .ToList();
      return alumnos;
    } 

  }
}
