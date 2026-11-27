using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
  public class AsistenciaClase : RegistroAsistencia{
    public int AsignacionMateriaId { get; set; }
    public AsignacionMateria AsignacionMateria { get; set; } = null!;
  }
}
