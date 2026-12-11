namespace Asistencia_BusinessLayer.DTOs;

public record EntradaPresentesDto(int Curso, DateOnly Fecha, string? Observacion, DateTime? ModificadoEn);