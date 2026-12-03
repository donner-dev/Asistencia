using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services {
  public interface IAlumnosService {

    Task<AlumnoDto?> ObtenerPorId(int alumnoId);
    Task<IEnumerable<AlumnoDto>> ObtenerTodos();
    Task Eliminar(int alumnoId);
  }
}
