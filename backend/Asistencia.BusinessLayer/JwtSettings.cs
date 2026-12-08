using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer {
  public class JwtSettings {

    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public int HorasValidez { get; set; } = 12;
  }
}
