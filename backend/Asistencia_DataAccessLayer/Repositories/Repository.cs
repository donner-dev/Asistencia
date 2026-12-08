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


    //implementacion de los genericos, usando ganchito para dbSet pidiendole cosa
    public T? ObtenerPorId(int id) {
      T? entidad = _dbSet.Find(id);
      return entidad;
    }

    public List<T> ObtenerTodos() {
      List<T> lista = _dbSet.ToList();
      return lista;
    }

    public void Agregar(T entidad) {
      _dbSet.Add(entidad);
    }

    public void Actualizar(T entidad) {
      _dbSet.Update(entidad);
    }

    public void Guardar() {
      _context.SaveChanges();
    }

  }
}
