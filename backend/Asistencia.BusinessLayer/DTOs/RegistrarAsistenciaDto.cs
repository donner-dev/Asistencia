namespace Asistencia_BusinessLayer.DTOs
{
    public class RegistrarAsistenciaDto
    {
        public int AlumnoId { get; set; }
        public int AsignacionMateriaId { get; set; } // La "Clase" (Curso+Materia+Docente)
        public DateOnly Fecha { get; set; } = DateOnly.FromDateTime(DateTime.Today);
        public int AnioLectivo { get; set; } = DateTime.Today.Year;
        public string Estado { get; set; } = string.Empty; // PRESENTE, AUSENTE, TARDANZA, RETIRADO, etc.
        public string? Observacion { get; set; } // Obligatoria para RETIRADO o Carga Retroactiva
    }
}
