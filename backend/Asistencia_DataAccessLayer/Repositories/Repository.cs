using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Asistencia_DataAccessLayer.Repositories {
  public class Repository<T> : IRepository<T> where T : class {
    //cositas de la DB
    //accesible desde aca y sus clases derivadas nomas. pa seguridad
    protected readonly AsistenciaDbContext _context; //acordate que con _ van los campos privados
    protected readonly DbSet<T> _dbSet;

    public Repository(AsistenciaDbContext context) { //recibe DbContext x inyeccion de dependencias
      _context = context;
      _dbSet = context.Set<T>(); //en ADbC definimos entidades con tablas. aca dice "la tabla q corresponda a T"
    }

    public async Task<T?> ObtenerPorId(int id) => await _dbSet.FindAsync(id);
    //cada metodo va atener q ser implementado,
    //con asincrono porque va a tardar y no puede parar todo el programa
    //Task<T?> el resultado puede ser de tipo T ( a definir segun quien lo shame) o nulo
    //  =>   =  miembro con cuerpo de expresion  (reemplaza el bloque de return) (Shortcut)
    public async Task<List<T>> ObtenerTodos() => await _dbSet.ToListAsync();

    public void Agregar(T entidad) =>  _dbSet.AddAsync(entidad);

    public void Actualizar(T entidad) => _dbSet.Update(entidad);

//no hay ELIMINAR. es baja logica manejada por los Services
      
     

    public async Task Guardar() => await _context.SaveChangesAsync();


  }
}
