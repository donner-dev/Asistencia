using System.Text.Json.Serialization;

namespace Asistencia_BusinessLayer.DTOs {
  public record LoginResponseDTO(
    int UsuarioId,
    string Nombre,
    string Apellido,
    string Email,
    string Rol,
    [property: JsonIgnore] string Token
  );
}
