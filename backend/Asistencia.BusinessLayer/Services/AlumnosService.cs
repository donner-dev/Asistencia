using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_BusinessLayer.Services;

public class AlumnoService : IAlumnoService {
  private readonly IAlumnoRepository _alumnoRepository;

  public AlumnoService(IAlumnoRepository alumnoRepository) {
    _alumnoRepository = alumnoRepository;
  }

  public List<AlumnoDto> ObtenerActivos() {
    List<Alumno> alumnos = _alumnoRepository.ObtenerActivos();
    List<AlumnoDto> dtos = ConvertirALista(alumnos);
    return dtos;
  }

  public ResultadoServicio<List<AlumnoDto>> ObtenerActivosPorCurso(int curso) {
    bool cursoValido = Enum.IsDefined(typeof(AnioCurso), curso);

    if (cursoValido == false) {
      return ResultadoServicio<List<AlumnoDto>>.Fallido(
          TipoResultado.Invalido, "El curso debe ser un número del 1 al 6");
    }

    AnioCurso anioCurso = (AnioCurso)curso;
    List<Alumno> alumnos = _alumnoRepository.ObtenerActivosPorCurso(anioCurso);
    List<AlumnoDto> dtos = ConvertirALista(alumnos);

    return ResultadoServicio<List<AlumnoDto>>.Correcto(dtos);
  }

  public ResultadoServicio<AlumnoDto> ObtenerPorId(int id) {
    Alumno? alumno = _alumnoRepository.ObtenerPorId(id);

    if (alumno == null || alumno.Activo == false) {
      return ResultadoServicio<AlumnoDto>.Fallido(
          TipoResultado.NoEncontrado, $"Alumno con ID {id} no encontrado");
    }

    return ResultadoServicio<AlumnoDto>.Correcto(ConvertirADto(alumno));
  }

  public ResultadoServicio<AlumnoDto> ObtenerPorDni(int dni) {
    Alumno? alumno = _alumnoRepository.ObtenerPorDni(dni);

    if (alumno == null || alumno.Activo == false) {
      return ResultadoServicio<AlumnoDto>.Fallido(
          TipoResultado.NoEncontrado, $"Alumno con DNI {dni} no encontrado");
    }

    return ResultadoServicio<AlumnoDto>.Correcto(ConvertirADto(alumno));
  }

  public ResultadoServicio<AlumnoDto> Crear(AlumnoGuardarDto dto) {
    string? error = ValidarDatos(dto);

    if (error != null) {
      return ResultadoServicio<AlumnoDto>.Fallido(TipoResultado.Invalido, error);
    }

    Alumno? existente = _alumnoRepository.ObtenerPorDni(dto.Dni);

    if (existente != null) {
      return ResultadoServicio<AlumnoDto>.Fallido(
          TipoResultado.Conflicto, $"Ya existe un alumno con este DNI {dto.Dni}");
    }

    Alumno alumno = new Alumno();
    alumno.Dni = dto.Dni;
    alumno.Nombre = dto.Nombre.Trim();
    alumno.Apellido = dto.Apellido.Trim();
    alumno.FechaNacimiento = dto.FechaNacimiento;
    alumno.Curso = (AnioCurso)dto.Curso;
    alumno.Activo = true;

    _alumnoRepository.Agregar(alumno);
    _alumnoRepository.Guardar();

    return ResultadoServicio<AlumnoDto>.Correcto(ConvertirADto(alumno));
  }

  public ResultadoServicio<AlumnoDto> Actualizar(int id, AlumnoGuardarDto dto) {
    Alumno? alumno = _alumnoRepository.ObtenerPorId(id);

    if (alumno == null || alumno.Activo == false) {
      return ResultadoServicio<AlumnoDto>.Fallido(
          TipoResultado.NoEncontrado, $"Alumno con ID {id} no encontrado");
    }

    string? error = ValidarDatos(dto);

    if (error != null) {
      return ResultadoServicio<AlumnoDto>.Fallido(TipoResultado.Invalido, error);
    }

    Alumno? otroConMismoDni = _alumnoRepository.ObtenerPorDni(dto.Dni);

    if (otroConMismoDni != null && otroConMismoDni.Id != id) {
      return ResultadoServicio<AlumnoDto>.Fallido(
          TipoResultado.Conflicto, $"Ya existe otro alumno con este DNI {dto.Dni}");
    }

    alumno.Dni = dto.Dni;
    alumno.Nombre = dto.Nombre.Trim();
    alumno.Apellido = dto.Apellido.Trim();
    alumno.FechaNacimiento = dto.FechaNacimiento;
    alumno.Curso = (AnioCurso)dto.Curso;

    _alumnoRepository.Actualizar(alumno);
    _alumnoRepository.Guardar();

    return ResultadoServicio<AlumnoDto>.Correcto(ConvertirADto(alumno));
  }

  // "Eliminar" es una baja lógica: la fila queda en la base con Activo = false
  public ResultadoServicio<AlumnoDto> Eliminar(int id) {
    Alumno? alumno = _alumnoRepository.ObtenerPorId(id);

    if (alumno == null || alumno.Activo == false) {
      return ResultadoServicio<AlumnoDto>.Fallido(
          TipoResultado.NoEncontrado, $"Alumno con ID {id} no encontrado");
    }

    alumno.Activo = false;

    _alumnoRepository.Actualizar(alumno);
    _alumnoRepository.Guardar();

    return ResultadoServicio<AlumnoDto>.Correcto(ConvertirADto(alumno));
  }

  // Devuelve el mensaje de error, o null si los datos son válidos
  private string? ValidarDatos(AlumnoGuardarDto dto) {
    if (dto.Dni < 1000000 || dto.Dni > 99999999) {
      return "El DNI debe tener entre 7 y 8 dígitos";
    }

    if (string.IsNullOrWhiteSpace(dto.Nombre)) {
      return "El nombre es obligatorio";
    }

    if (string.IsNullOrWhiteSpace(dto.Apellido)) {
      return "El apellido es obligatorio";
    }

    DateOnly hoy = DateOnly.FromDateTime(DateTime.Today);

    if (dto.FechaNacimiento >= hoy) {
      return "La fecha de nacimiento debe ser anterior a hoy";
    }

    bool cursoValido = Enum.IsDefined(typeof(AnioCurso), dto.Curso);

    if (cursoValido == false) {
      return "El curso debe ser un número del 1 al 6";
    }

    return null;
  }

  private AlumnoDto ConvertirADto(Alumno alumno) {
    AlumnoDto dto = new AlumnoDto(
        alumno.Id,
        alumno.Dni,
        alumno.Nombre,
        alumno.Apellido,
        alumno.FechaNacimiento,
        (int)alumno.Curso);

    return dto;
  }

  private List<AlumnoDto> ConvertirALista(List<Alumno> alumnos) {
    List<AlumnoDto> resultado = new List<AlumnoDto>();

    foreach (Alumno alumno in alumnos) {
      resultado.Add(ConvertirADto(alumno));
    }

    return resultado;
  }
}