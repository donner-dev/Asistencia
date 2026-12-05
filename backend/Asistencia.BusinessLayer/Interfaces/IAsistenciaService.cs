using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Interfaces
{
    public interface IAsistenciaService
    {
        /// <summary>
        /// Registra la asistencia aplicando todas las reglas de negocio.
        /// </summary>
        Task<AsistenciaResponseDto> RegistrarAsistenciaAsync(RegistrarAsistenciaDto dto, int usuarioIdQueRegistra);
    }
}
