using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {
  public class AlumnoDto {
  
      public int Id { get; set; }
      public string Nombre { get; set; }
      public string Apellido { get; set; }

    public AnioCurso Curso { get; set; }

    //esto hace falta aca? Si solo son relevantes los alumnos activos para el informe, habria que ver.
    //public bool Activo { get; set; } = true;


    public AlumnoDto(int id, string nombre, string apellido, AnioCurso curso) {
        Id = id;
        Nombre = nombre;
      Apellido = apellido;
      Curso = curso;
      }
   
  }
}
