using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.Services {
  public interface IRelojService {
    DateOnly HoyArgentina();
    DateTime AhoraUtc();
  }
}
