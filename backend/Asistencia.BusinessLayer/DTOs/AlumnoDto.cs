using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {
 

  public record AlumnoDto(
    int AlumnoId, 
    int Dni, 
    string Nombre, 
    string Apellido, 
    DateOnly FechaNacimiento, 
    int Curso);

  //no nos importa aca si es activo o no?

}

