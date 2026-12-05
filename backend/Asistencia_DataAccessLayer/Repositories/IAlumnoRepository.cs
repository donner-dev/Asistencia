using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Repositories {
  public interface IAlumnoRepository : IRepository<Alumno> {
    Alumno? ObtenerPorDni(int dni);
    List<Alumno> ObtenerActivos();
    List<Alumno> ObtenerActivosPorCurso(AnioCurso curso);
  }
}
