using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.Services {
  public class AlumnosService : IAlumnosService {


    private readonly IRepository<Alumno> _alumnos;  //acordate que siempre lo primero en un servioce va a ser instanciar de forma privada el repository correspondiente

    public AlumnosService(IRepository<Alumno> alumnos) {
      _alumnos = alumnos;   
    }

    public async Task<AlumnoDto?> ObtenerPorId(int alumnoId) {
      var alumno = await _alumnos.ObtenerPorId(alumnoId); //devuelve objeto?
      if (alumno == null) return null;
      var alumnodto = new AlumnoDto(alumno.Id, alumno.Nombre, alumno.Apellido, alumno.Curso);
      return alumnodto;
    }


    public async Task<IEnumerable<AlumnoDto>> ObtenerTodos() {
      var alumnos = await _alumnos.ObtenerTodos();
      return alumnos.Select(a => new AlumnoDto(a.Id, a.Nombre, a.Apellido, a.Curso));
    }
  

    public async Task Eliminar(int alumnoId) {
      var alumno = await _alumnos.ObtenerPorId(alumnoId);   // busco al alumno

      if (alumno == null)
        throw new InvalidOperationException("El alumno no existe.");

      alumno.Activo = false;       // la baja lógica: no se borra, se marca
      _alumnos.Actualizar(alumno); // aviso que cambió
      await _alumnos.Guardar();    // lo escribo en la base
    }
  }
}
