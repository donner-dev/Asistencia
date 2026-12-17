using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services;

public interface IUsuarioService {
  Task<ResultadoServicio<string>> RestablecerPasswordAsync(int usuarioId, CambiarPasswordDto dto);
}