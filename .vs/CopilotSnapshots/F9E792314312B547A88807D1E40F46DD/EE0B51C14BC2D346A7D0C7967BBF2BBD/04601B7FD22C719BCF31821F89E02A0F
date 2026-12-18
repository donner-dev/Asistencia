using Asistencia_DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Asistencia_DataAccessLayer.Data {
  public class AsistenciaDbContext : IdentityDbContext<Usuario, RolIdentity, int> {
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
    public DbSet<InconsistenciaAtendida> InconsistenciasAtendidas => Set<InconsistenciaAtendida>();


    protected override void OnModelCreating(ModelBuilder modelBuilder) {
      base.OnModelCreating(modelBuilder);
      modelBuilder.Entity<Usuario>().ToTable("Usuarios");
      modelBuilder.Entity<Usuario>().Property(u => u.Email).HasMaxLength(254);
      modelBuilder.Entity<Usuario>().Property(u => u.UserName).HasMaxLength(254);
      modelBuilder.Entity<Usuario>().Property(u => u.NormalizedEmail).HasMaxLength(254);
      modelBuilder.Entity<Usuario>().Property(u => u.NormalizedUserName).HasMaxLength(254);
      modelBuilder.Entity<Usuario>().Property(u => u.PasswordHash).HasMaxLength(256);
      modelBuilder.Entity<Usuario>().HasIndex(u => u.NormalizedEmail)
          .IsUnique()
          .HasDatabaseName("EmailIndex");

      modelBuilder.Entity<AsistenciaDiaria>().HasIndex(a => new {a.AlumnoId, a.Fecha}).IsUnique();
      modelBuilder.Entity<AsistenciaDiaria>().HasIndex(a => a.SyncUUID).IsUnique();
      modelBuilder.Entity<AsistenciaClase>().HasIndex(a => new { a.AlumnoId, a.Fecha, a.AsignacionMateriaId }).IsUnique();
      modelBuilder.Entity<AsistenciaClase>().HasIndex(a => a.SyncUUID).IsUnique();
      modelBuilder.Entity<InconsistenciaAtendida>()
          .HasIndex(a => new { a.AsistenciaClaseId, a.Tipo, a.AsistenciaClaseModificadoEn, a.AsistenciaDiariaModificadoEn })
          .IsUnique();

      //eehh está rarito este, revisalo


      modelBuilder.Entity<AsignacionMateria>().HasIndex(a => new { a.Curso, a.MateriaId, a.DocenteId }).IsUnique();
      modelBuilder.Entity<Alumno>().HasIndex(a => a.Dni).IsUnique(); //pq no puede haber un alumno con mismo dni
      modelBuilder.Entity<Docente>().HasIndex(d => d.UsuarioId).IsUnique(); //pq no puede haber dos docentes con el mismo usuario
      modelBuilder.Entity<Materia>().HasIndex(m => m.Nombre).IsUnique(); //no pueden haber materias repetidas
      //no cascade delete.
      // agarra todas las entidades. Para cada entidad 'e'  agarra sus claves foraneas y las aplana en una sola lista
      // entonces foreach recorre la lista de todas las claves foraneas
      //y  a cada una le cambia el DeleteBehavior a Restrict (no borrar en cascada)
      //listo q capo q soy
      foreach (var fk in modelBuilder.Model.GetEntityTypes()
                   .Where(e => e.ClrType.Namespace == typeof(Usuario).Namespace)
                   .SelectMany(e => e.GetForeignKeys()))
        fk.DeleteBehavior = DeleteBehavior.Restrict;









      // Datos iniciales: materias de prueba (la lista real la pasa M)
      modelBuilder.Entity<Materia>().HasData(
          new Materia { Id = 1, Nombre = "Matemática" },
          new Materia { Id = 2, Nombre = "Lengua" },
          new Materia { Id = 3, Nombre = "Historia" });
    }
  }
}
