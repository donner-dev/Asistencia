using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services;

public interface IAlumnoService {
  List<AlumnoDto> ObtenerActivos();
  ResultadoServicio<List<AlumnoDto>> ObtenerActivosPorCurso(int curso);
  ResultadoServicio<AlumnoDto> ObtenerPorId(int id);
  ResultadoServicio<AlumnoDto> ObtenerPorDni(int dni);
  ResultadoServicio<AlumnoDto> Crear(AlumnoGuardarDto dto);
  ResultadoServicio<AlumnoDto> Actualizar(int id, AlumnoGuardarDto dto);
  ResultadoServicio<AlumnoDto> Eliminar(int id);
}