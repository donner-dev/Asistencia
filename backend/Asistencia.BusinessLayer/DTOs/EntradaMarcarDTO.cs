namespace Asistencia_BusinessLayer.DTOs;

public record EntradaMarcarDto(
    int AlumnoId,
    DateOnly Fecha,
    string Estado,
    bool Tardanza,
    TimeOnly? HoraIngreso,
    string? Observacion,
        TimeOnly? HoraRetiro,
    string? MotivoRetiro,
    DateTime? ModificadoEn);


