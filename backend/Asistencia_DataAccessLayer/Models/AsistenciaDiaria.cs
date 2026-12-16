using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Asistencia_DataAccessLayer.Models {

  public class AsistenciaDiaria : RegistroAsistencia {

    public bool Tardanza { get; set; } = false; 
    public TimeOnly? HoraIngreso { get; set; }   // solo si llegó tarde (tardanza) debe ser obligatorio para tardanza
    public TimeOnly? HoraRetiro { get; set; }    // solo si se fue antes (Retirado)
    [MaxLength(500)]
    public string? MotivoRetiro { get; set; }        // solo si se fue antes (Retirado)
  }

}
