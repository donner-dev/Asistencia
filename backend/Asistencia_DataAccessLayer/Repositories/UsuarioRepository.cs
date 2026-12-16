using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;

//para loguear a algiuen necesito buscarlo por mail.

namespace Asistencia_DataAccessLayer.Repositories {
  public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository   //heredás de este, pero usas interfaz de este
    {
    //aca iria el constructor que recibe el DbContext y lo pasa al base constructor
    public UsuarioRepository(AsistenciaDbContext context)
      : base(context) { } //aca iria options
    //pq claro, todo repo necesita un constructor. Y el repo necesita de la ADbC, entonces va como arg, y se la llama context. y por alguna razon hay que aclarar de donde hereda eso. 
    
    public Usuario? ObtenerPorEmail(string email)
    {
      return _dbSet.FirstOrDefault(u => u.Email == email);
    }

    public string? ObtenerRol(int usuarioId)
    {
      return (from userRole in _context.UserRoles
              join role in _context.Roles on userRole.RoleId equals role.Id
              where userRole.UserId == usuarioId
              select role.Name).FirstOrDefault();
    }
  }
}
