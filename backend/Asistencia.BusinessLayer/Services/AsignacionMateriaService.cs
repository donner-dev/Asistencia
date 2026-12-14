using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_BusinessLayer.Services;

public class AsignacionMateriaService : IAsignacionMateriaService {
  private readonly IAsignacionMateriaRepository _asignacionRepository;
  private readonly IRepository<Materia> _materiaRepository;
  private readonly IDocenteRepository _docenteRepository;

  public AsignacionMateriaService(
      IAsignacionMateriaRepository asignacionRepository,
      IRepository<Materia> materiaRepository,
      IDocenteRepository docenteRepository) {
    _asignacionRepository = asignacionRepository;
    _materiaRepository = materiaRepository;
    _docenteRepository = docenteRepository;
  }

  public List<AsignacionMateriaDto> ObtenerActivas() {
    List<AsignacionMateria> asignaciones = _asignacionRepository.ObtenerActivas();
    return ConvertirALista(asignaciones);
  }

  public ResultadoServicio<List<AsignacionMateriaDto>> ObtenerActivasPorCurso(int curso) {
    bool cursoValido = Enum.IsDefined(typeof(AnioCurso), curso);

    if (cursoValido == false) {
      return ResultadoServicio<List<AsignacionMateriaDto>>.Fallido(
          TipoResultado.Invalido, "El curso debe ser un número del 1 al 6");
    }

    AnioCurso anioCurso = (AnioCurso)curso;
    List<AsignacionMateria> asignaciones = _asignacionRepository.ObtenerActivasPorCurso(anioCurso);

    return ResultadoServicio<List<AsignacionMateriaDto>>.Correcto(ConvertirALista(asignaciones));
  }

  public ResultadoServicio<AsignacionMateriaDto> ObtenerPorId(int id) {
    AsignacionMateria? asignacion = _asignacionRepository.ObtenerPorIdConDetalle(id);

    if (asignacion == null || asignacion.Activo == false) {
      return ResultadoServicio<AsignacionMateriaDto>.Fallido(
          TipoResultado.NoEncontrado, $"Asignación con ID {id} no encontrada");
    }

    return ResultadoServicio<AsignacionMateriaDto>.Correcto(ConvertirADto(asignacion));
  }

  public ResultadoServicio<AsignacionMateriaDto> Crear(AsignacionMateriaGuardarDto dto) {
    bool cursoValido = Enum.IsDefined(typeof(AnioCurso), dto.Curso);

    if (cursoValido == false) {
      return ResultadoServicio<AsignacionMateriaDto>.Fallido(
          TipoResultado.Invalido, "El curso debe ser un número del 1 al 6");
    }

    Materia? materia = _materiaRepository.ObtenerPorId(dto.MateriaId);

    if (materia == null) {
      return ResultadoServicio<AsignacionMateriaDto>.Fallido(
          TipoResultado.Invalido, "La materia no existe");
    }

    Docente? docente = _docenteRepository.ObtenerPorId(dto.DocenteId);

    if (docente == null || docente.Activo == false) {
      return ResultadoServicio<AsignacionMateriaDto>.Fallido(
          TipoResultado.Invalido, "El docente no existe");
    }

    AnioCurso anioCurso = (AnioCurso)dto.Curso;

    AsignacionMateria? existente = _asignacionRepository.ObtenerPorCombinacion(
        anioCurso, dto.MateriaId, dto.DocenteId);

    if (existente != null) {
      if (existente.Activo == true) {
        return ResultadoServicio<AsignacionMateriaDto>.Fallido(
            TipoResultado.Conflicto, "Esa asignación ya existe");
      }

      // Existía y estaba dada de baja: se reactiva
      existente.Activo = true;

      _asignacionRepository.Actualizar(existente);
      _asignacionRepository.Guardar();

      return ResultadoServicio<AsignacionMateriaDto>.Correcto(ConvertirADto(existente));
    }

    AsignacionMateria asignacion = new AsignacionMateria();
    asignacion.Curso = anioCurso;
    asignacion.MateriaId = dto.MateriaId;
    asignacion.DocenteId = dto.DocenteId;
    asignacion.Activo = true;
    asignacion.Materia = materia;
    asignacion.Docente = docente;

    _asignacionRepository.Agregar(asignacion);
    _asignacionRepository.Guardar();

    return ResultadoServicio<AsignacionMateriaDto>.Correcto(ConvertirADto(asignacion));
  }

  // Baja lógica
  public ResultadoServicio<AsignacionMateriaDto> Eliminar(int id) {
    AsignacionMateria? asignacion = _asignacionRepository.ObtenerPorIdConDetalle(id);

    if (asignacion == null || asignacion.Activo == false) {
      return ResultadoServicio<AsignacionMateriaDto>.Fallido(
          TipoResultado.NoEncontrado, $"Asignación con ID {id} no encontrada");
    }

    asignacion.Activo = false;

    _asignacionRepository.Actualizar(asignacion);
    _asignacionRepository.Guardar();

    return ResultadoServicio<AsignacionMateriaDto>.Correcto(ConvertirADto(asignacion));
  }

  private AsignacionMateriaDto ConvertirADto(AsignacionMateria asignacion) {
    AsignacionMateriaDto dto = new AsignacionMateriaDto(
        asignacion.Id,
        (int)asignacion.Curso,
        asignacion.MateriaId,
        asignacion.Materia.Nombre,
        asignacion.DocenteId,
        asignacion.Docente.Nombre,
        asignacion.Docente.Apellido);

    return dto;
  }

  private List<AsignacionMateriaDto> ConvertirALista(List<AsignacionMateria> asignaciones) {
    List<AsignacionMateriaDto> resultado = new List<AsignacionMateriaDto>();

    foreach (AsignacionMateria asignacion in asignaciones) {
      resultado.Add(ConvertirADto(asignacion));
    }

    return resultado;
  }
}