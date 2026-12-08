namespace Asistencia_BusinessLayer.DTOs {
  public record MateriaDto(int Id, string Nombre);

  //lo mismo que:

  //public class MateriaDTO {
  //  public int Id { get; set; }
  //  public string Nombre { get; set; }
  //  public MateriaDTO(int id, string nombre) {
  //    Id = id;
  //    Nombre = nombre;
  //  }
  //}
}
