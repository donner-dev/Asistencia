using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
  public class Alumno {
    public int AlumnoId { get; set; }
    public int Dni { get; set; }
    public string Nombre { get; set; } = "";

    public string Apellido { get; set; } = "";
    public DateOnly FechaNacimiento { get; set; }
    //PREVIA para fase 2: inclusión del elemento "Combi"  y sus variables
    public ModalidadTraslado? ModalidadTraslado { get; set; }


    public AnioCurso Curso { get; set; }

    public bool Activo { get; set; } = true;

  }
}
