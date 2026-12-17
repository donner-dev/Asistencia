using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {
  public record AlumnoGuardarDto(
      [Range(1000000, 99999999)] int Dni,
      [Required, StringLength(100)] string Nombre,
      [Required, StringLength(100)] string Apellido,
      DateOnly FechaNacimiento,
      [Range(1, 6)] int Curso);
}
