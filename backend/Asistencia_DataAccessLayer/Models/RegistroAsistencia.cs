using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
  public class RegistroAsistencia {
    public int IdAsistencia { get; set; }
    public int AlumnoId { get; set; }


    public Alumno Alumno { get; set; } = null!;
    public DateOnly Fecha { get; set; }

    public EstadoAsistencia Estado { get; set; }

    public string? Observacion { get; set; }

    public int CargadoPorUsuarioId { get; set; }

    public DateTime CreadoEn { get;set; }


  }
}
