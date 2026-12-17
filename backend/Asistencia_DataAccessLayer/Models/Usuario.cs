using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Asistencia_DataAccessLayer.Models {
  public class Usuario : IdentityUser<int> {
    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = "";

    [Required]
    [MaxLength(100)]
    public string Apellido { get; set; } = "";

    public bool Activo { get; set; } = true;
  }
}
