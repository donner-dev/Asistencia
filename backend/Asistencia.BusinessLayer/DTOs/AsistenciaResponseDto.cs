namespace Asistencia_BusinessLayer.DTOs
{
    public class AsistenciaResponseDto
    {
        public int Id { get; set; }
        public int AlumnoId { get; set; }
        public string NombreAlumno { get; set; } = string.Empty;
        public string EstadoFinal { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
    }
}
