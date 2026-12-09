using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services;

public interface IAsignacionMateriaService {
  List<AsignacionMateriaDto> ObtenerActivas();
  ResultadoServicio<List<AsignacionMateriaDto>> ObtenerActivasPorCurso(int curso);
  ResultadoServicio<AsignacionMateriaDto> ObtenerPorId(int id);
  ResultadoServicio<AsignacionMateriaDto> Crear(AsignacionMateriaGuardarDto dto);
  ResultadoServicio<AsignacionMateriaDto> Eliminar(int id);
}