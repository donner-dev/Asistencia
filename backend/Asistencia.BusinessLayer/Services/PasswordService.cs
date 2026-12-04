using System;
using System.Collections.Generic;
using System.Text;
using BCrypt.Net;

namespace Asistencia_BusinessLayer.Services {
  public class PasswordService : IPasswordService {
    public string Hashear(string password) {
      // Implement password hashing logic here
      return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verificar(string password, string hash) {
      // Implement password verification logic here
      return BCrypt.Net.BCrypt.Verify(password, hash);
    }
  }
}
