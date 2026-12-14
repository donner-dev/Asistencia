using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.Services {
  public class RelojService : IRelojService {
    private static readonly TimeZoneInfo ZonaArgentina = TimeZoneInfo.FindSystemTimeZoneById(
      OperatingSystem.IsWindows()
        ? "Argentina Standard Time"
        : "America/Argentina/Buenos_Aires");

    public DateOnly HoyArgentina() {
      return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ZonaArgentina));
    } 

    public DateTime AhoraUtc() {
      return DateTime.UtcNow;
    }
  }
}
