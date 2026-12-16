using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs {


  public record AlumnoDto(
    [Range(1, int.MaxValue)] int AlumnoId, 
    [Range(1000000, 99999999)] int Dni, 
    [Required, StringLength(100)] string Nombre, 
    [Required, StringLength(100)] string Apellido, 
    DateOnly FechaNacimiento, 
    [Range(1, 6)] int Curso);

  //no nos importa aca si es activo o no?

}

