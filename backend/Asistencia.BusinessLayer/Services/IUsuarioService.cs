using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services;

public interface IUsuarioService {
  ResultadoServicio<string> RestablecerPassword(int usuarioId, CambiarPasswordDto dto);
}