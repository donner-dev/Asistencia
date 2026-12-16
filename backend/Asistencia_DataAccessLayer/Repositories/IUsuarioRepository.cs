using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models;

namespace Asistencia_DataAccessLayer.Repositories {
  public interface IUsuarioRepository : IRepository<Usuario> {
    Usuario? ObtenerPorEmail(string email);
    string? ObtenerRol(int usuarioId);
  }
}
