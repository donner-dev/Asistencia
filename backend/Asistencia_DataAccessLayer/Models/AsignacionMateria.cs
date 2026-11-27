using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {

  //seria
  //ESTE docente da ESTA materia a ESTE curso
  //DOCENTE + MATERIA + ANIOCURSO(enum) ?

  public class AsignacionMateria {
    public int Id { get; set; }
    public bool Activo { get; set; } = true;

    public AnioCurso curso { get; set; }
    //____________

    public int MateriaId { get; set; } //FK lo q guardo
    public Materia Materia { get; set; } = null!; //el coso en sí

    //____________
      public int DocenteId { get; set; } //FK
    public Docente Docente { get; set; } = null!; 



  }
}
