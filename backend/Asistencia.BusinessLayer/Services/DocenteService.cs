using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Models.enums;
using Asistencia_DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
namespace Asistencia_BusinessLayer.Services {
  public class DocenteService : IDocenteService {


    private readonly IDocenteRepository _docenteRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordService _passwordService;

    public DocenteService(
                            IDocenteRepository docenteRepository,
                            IUsuarioRepository usuarioRepository,
                            IPasswordService passwordService) 
    {
      _docenteRepository = docenteRepository;
      _usuarioRepository = usuarioRepository;
      _passwordService = passwordService;
    }
    //el constructor que "buiildea" el servicio , le inyecta el repositorio de docentes y el de usuarios. asi podemos usarlo para crear un docente y un usuario al mismo tiempo, o buscar un docente y su usuario asociado, etc
    //y el servicio de password obvio


    //C

    public ResultadoServicio<DocenteDto> Crear(DocenteGuardarDTO dto) {

      string? error = ValidarDatos(dto.Nombre, dto.Apellido, dto.Email);

      if (error != null) {
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Invalido, error);
      }

      string password = "";

      if (dto.Password != null) {
        password = dto.Password;
      }
      if (password.Length < 8) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.Invalido, "La contraseña es obligatoria y debe tener al menos 8 caracteres");
      }


      string email = dto.Email.Trim().ToLowerInvariant();
      Usuario? usuarioExistente = _usuarioRepository.ObtenerPorEmail(email);
      if (usuarioExistente != null) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.Conflicto, $"Ya existe un usuario con el email {email}");
      }
      string passwordHash = _passwordService.Hashear(password);
      //aca sucede la magia. creamos nueva instancia de usuario Y de docente, y le asignamos al docente el usuario que acabamos de crear. y luego lo agregamos al repo de docentes, que a su vez agrega al repo de usuarios. y luego guardamos todo en la db.
      Usuario nuevoUsuario = new Usuario {
        Nombre = dto.Nombre.Trim(),
        Apellido = dto.Apellido.Trim(),
        Email = email,
        PasswordHash = passwordHash,
        Rol = RolUsuario.Docente,
        Activo = true
      };
      Docente nuevoDocente = new Docente {
        Nombre = dto.Nombre.Trim(),
        Apellido = dto.Apellido.Trim(),
        Activo = true,
        Usuario = nuevoUsuario
      };
      _docenteRepository.Agregar(nuevoDocente);
      _docenteRepository.Guardar();
      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(nuevoDocente));
    }


    //R
    //este servicio transforma lo que obtiene del repo (que viene de db) y lo procesa en Dtos que le alimenta al controller.
    //entonces lo primero es una funcion para procesar eso
    private DocenteDto ConvertirADto(Docente docente) {
      DocenteDto dto = new DocenteDto(
          docente.Id,
          docente.UsuarioId,
          docente.Nombre,
          docente.Apellido,
          docente.Usuario.Email);

      return dto;
    }

    public List<DocenteDto> ObtenerActivos() {
      List<Docente> docentes = _docenteRepository.ObtenerActivos();
      List<DocenteDto> docentesDto = new List<DocenteDto>();
      foreach (Docente docente in docentes) {
        docentesDto.Add(ConvertirADto(docente));
      }
      return docentesDto;
    }

    public ResultadoServicio<DocenteDto> ObtenerPorId(int id) {
      Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(id);

      if (docente == null || docente.Activo == false) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.NoEncontrado, $"Docente con ID {id} no encontrado");
      }

      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }



    //U
    public ResultadoServicio<DocenteDto> Actualizar(int id, DocenteGuardarDTO dto) {
      Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(id);

      if (docente == null || docente.Activo == false) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.NoEncontrado, $"Docente con ID {id} no encontrado");
      }

      string? error = ValidarDatos(dto.Nombre, dto.Apellido, dto.Email);

      if (error != null) {
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Invalido, error);
      }


      string passwordNueva = "";

      if (dto.Password != null) {
        passwordNueva = dto.Password;
      }

      if (passwordNueva.Length > 0 && passwordNueva.Length < 8) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.Invalido, "La contraseña debe tener al menos 8 caracteres");
      }

      string email = dto.Email.Trim().ToLowerInvariant();

      Usuario? otroUsuario = _usuarioRepository.ObtenerPorEmail(email);

      if (otroUsuario != null && otroUsuario.Id != docente.UsuarioId) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.Conflicto, $"Ya existe un usuario con el email {email}");
      }

      docente.Nombre = dto.Nombre.Trim();
      docente.Apellido = dto.Apellido.Trim();
      docente.Usuario.Nombre = dto.Nombre.Trim();
      docente.Usuario.Apellido = dto.Apellido.Trim();
      docente.Usuario.Email = email;

      _docenteRepository.Actualizar(docente);
      _docenteRepository.Guardar();

      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }


    //D
    // Baja lógica
    public ResultadoServicio<DocenteDto> Eliminar(int id) {
      Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(id);

      if (docente == null || docente.Activo == false) {
        return ResultadoServicio<DocenteDto>.Fallido(
            TipoResultado.NoEncontrado, $"Docente con ID {id} no encontrado");
      }

      docente.Activo = false;
      docente.Usuario.Activo = false;

      _docenteRepository.Actualizar(docente);
      _docenteRepository.Guardar();

      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }


    private string? ValidarDatos(string nombre, string apellido, string email) {
      if (string.IsNullOrWhiteSpace(nombre)) {
        return "El nombre es obligatorio";
      }

      if (string.IsNullOrWhiteSpace(apellido)) {
        return "El apellido es obligatorio";
      }

      if (string.IsNullOrWhiteSpace(email) || email.Contains("@") == false || email.Contains(".") == false) {
        return "El email no es válido";
      }

      return null;
    }

  }
}
