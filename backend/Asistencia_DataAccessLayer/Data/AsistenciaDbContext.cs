using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace Asistencia.Api.DAL.Data {
  public class AsistenciaDbContext : DbContext {
    //heredo la case de EntityFramework (inclut el Set<T> para poder crear las tablas de la base de datos)
    //y el savechanges pa guardar los cambios
    public AsistenciaDbContext(DbContextOptions<AsistenciaDbContext> options) : base(options) 
      {
      //dbcontext opchons
      //esto que hace?
      // ete e el constructor. recibe las opciones (connectstring) y las pasa a la clase base con wel :base(options)
      //eso se lo manda AddDbContext desde Program.cs (mas adelante) (si dios quiere)
      }
    //cada dbset es una tabla. 
    public DbSet<Usuario> Usuarios => Set<Usuario>(); //evita alerta de nulos.
    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<Alumno> Alumnos => Set<Alumno>();
    public DbSet<Materia> Materias => Set<Materia>();
    public DbSet<AsignacionMateria> AsignacionesMateria => Set<AsignacionMateria>();
    public DbSet<AsistenciaDiaria> AsistenciasDiarias => Set<AsistenciaDiaria>();
    public DbSet<AsistenciaClase> AsistenciasClases => Set<AsistenciaClase>();


    protected override void OnModelCreating(ModelBuilder modelBuilder) {
      // fijarme dsp en documentacion que va acá
    }
  }
}
