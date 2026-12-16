
using Asistencia_BusinessLayer.DTOs;
using Asistencia_BusinessLayer.Common;

namespace Asistencia_BusinessLayer.Services {
  public interface IDocenteService {
    List<DocenteDto> ObtenerActivos();
    ResultadoServicio<DocenteDto> ObtenerPorId(int id);
    Task<ResultadoServicio<DocenteDto>> Crear(DocenteGuardarDTO dto);
    Task<ResultadoServicio<DocenteDto>> Actualizar(int id, DocenteGuardarDTO dto);
    Task<ResultadoServicio<DocenteDto>> Eliminar(int id);
  }
}
