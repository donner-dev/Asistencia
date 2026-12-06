using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.Services {
  public interface IPasswordService {
    string Hashear(string password);
    bool Verificar(string password, string hash);
  }
}
