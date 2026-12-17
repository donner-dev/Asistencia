using System.ComponentModel.DataAnnotations;

namespace Asistencia_BusinessLayer.DTOs {
  public record RegisterDTO(
    [property: Required, EmailAddress] string Email,
    [property: Required, MinLength(8)] string Password,
    [property: Required, StringLength(100)] string Nombre,
    [property: Required, StringLength(100)] string Apellido
  );
}
