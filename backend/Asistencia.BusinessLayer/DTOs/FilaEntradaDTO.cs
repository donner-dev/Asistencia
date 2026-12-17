namespace Asistencia_BusinessLayer.DTOs;
// (PARA LA ASISTENCIA DIARIA)
//   SCOPE PRECEPTOR


//el alumno + su estado diario
public record FilaEntradaDto(
    int AlumnoId,
    int Dni,
    string Nombre,
    string Apellido,
    string Estado, //SIN REGISTRAR (si no tiene fila el alum)
    bool Tardanza,
    TimeOnly? HoraIngreso,
    TimeOnly? HoraRetiro,
    string? MotivoRetiro,
    string? Observacion);