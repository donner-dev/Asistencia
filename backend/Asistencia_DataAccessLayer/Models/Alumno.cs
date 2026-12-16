using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Asistencia_DataAccessLayer.Models {
  public class Alumno {
    public int Id { get; set; }
    public int Dni { get; set; }
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string Apellido { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    public AnioCurso Curso { get; set; }

    public bool Activo { get; set; } = true;

  }
}
