using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services {
  public interface IAlumnosService {

   AlumnoDto? ObtenerPorId(int alumnoId);
    List<AlumnoDto> ObtenerTodos();
    void Eliminar(int alumnoId);
  }
}
