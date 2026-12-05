using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services
{
    public interface IAsistenciaService
    {
        ResultadoServicio<AsistenciaResponseDto> RegistrarEntradaDiaria(
            RegistrarAsistenciaDto dto, 
            int usuarioIdQueRegistra);

        ResultadoServicio<AsistenciaResponseDto> RegistrarAsistenciaClase(
            RegistrarAsistenciaDto dto, 
            int usuarioIdQueRegistra);
    }
}
