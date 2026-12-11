using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models;

namespace Asistencia_DataAccessLayer.Repositories {
  public interface IDocenteRepository : IRepository<Docente> {
    List<Docente> ObtenerActivos();
    Docente? ObtenerPorIdConUsuario(int usuarioId);
    Docente? ObtenerPorIdConUsuarioId(int docenteId);
  }
}
