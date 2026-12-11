using Asistencia_DataAccessLayer.Models.enums;

namespace Asistencia_BusinessLayer.DTOs
{
    public class RegistrarAsistenciaDto
    {
        public int AlumnoId { get; set; }
        public int AsignacionMateriaId { get; set; }
        public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public int AnioLectivo { get; set; } = DateTime.Today.Year;
        public EstadoAsistencia Estado { get; set; }
        public string? Observacion { get; set; }

        // Nuevos campos para Tardanza
        public bool EsTardanza { get; set; }
        public TimeOnly? HoraIngreso { get; set; }

        // Nuevos campos para Retiro
        public bool EsRetiro { get; set; }
        public TimeOnly? HoraRetiro { get; set; }
        public string? MotivoRetiro { get; set; }
    }
}
