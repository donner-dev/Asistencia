using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {
  public record AlumnoGuardarDto(int Dni, string Nombre, string Apellido, DateOnly FechaNacimiento, int Curso);
}
