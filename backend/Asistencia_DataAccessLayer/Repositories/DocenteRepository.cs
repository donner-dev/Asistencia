using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

namespace Asistencia_DataAccessLayer.Repositories {
  public class DocenteRepository : Repository<Docente>, IDocenteRepository {

    public DocenteRepository(AsistenciaDbContext context)
      : base(context)
      {
      
    }
    public List<Docente> ObtenerActivos() {

      List<Docente> docentes = _dbSet
       .Include(d => d.Usuario)
       .Where(d => d.Activo == true)
       .OrderBy(d => d.Apellido)
        .ThenBy(d => d.Nombre)
        .ToList();

      return docentes;
    }
    public Docente? ObtenerPorIdConUsuario(int usuarioId) {
     
      Docente? docente = _dbSet
        .Include (d=>d.Usuario)   
        .FirstOrDefault(d => d.UsuarioId == usuarioId);
      return docente;
    }

    public Docente? ObtenerPorIdConUsuarioId(int docenteId) {
      return _dbSet
        .Include(d => d.Usuario)
        .FirstOrDefault(d => d.Id == docenteId);
    }
  }
}
