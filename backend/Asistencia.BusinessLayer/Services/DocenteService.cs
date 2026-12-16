using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Data;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Asistencia_BusinessLayer.Services {
  public class DocenteService : IDocenteService {
    private readonly IDocenteRepository _docenteRepository;
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly UserManager<Usuario> _userManager;
    private readonly AsistenciaDbContext _dbContext;

    public DocenteService(
        IDocenteRepository docenteRepository,
        IUsuarioRepository usuarioRepository,
        UserManager<Usuario> userManager,
        AsistenciaDbContext dbContext) {
      _docenteRepository = docenteRepository;
      _usuarioRepository = usuarioRepository;
      _userManager = userManager;
      _dbContext = dbContext;
    }

    public async Task<ResultadoServicio<DocenteDto>> Crear(DocenteGuardarDTO dto) {
      string? error = ValidarDatos(dto.Nombre, dto.Apellido, dto.Email);
      if (error is not null)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Invalido, error);

      if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Invalido,
            "La contraseña es obligatoria y debe tener al menos 8 caracteres");

      string email = dto.Email.Trim().ToLowerInvariant();
      if (await _userManager.FindByEmailAsync(email) is not null)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Conflicto,
            $"Ya existe un usuario con el email {email}");

      await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
          await _dbContext.Database.BeginTransactionAsync();
      Usuario user = new() {
        UserName = email,
        Email = email,
        Nombre = dto.Nombre.Trim(),
        Apellido = dto.Apellido.Trim(),
        Activo = true
      };
      IdentityResult createResult = await _userManager.CreateAsync(user, dto.Password);
      if (!createResult.Succeeded) {
        await transaction.RollbackAsync();
        return IdentityFailure(createResult, email);
      }

      IdentityResult roleResult = await _userManager.AddToRoleAsync(user, "Docente");
      if (!roleResult.Succeeded) {
        await transaction.RollbackAsync();
        return IdentityFailure(roleResult, email);
      }

      Docente docente = new() {
        Nombre = user.Nombre,
        Apellido = user.Apellido,
        Activo = true,
        Usuario = user
      };
      _docenteRepository.Agregar(docente);
      await _dbContext.SaveChangesAsync();
      await transaction.CommitAsync();
      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }

    private DocenteDto ConvertirADto(Docente docente) {
      return new DocenteDto(
          docente.Id,
          docente.UsuarioId,
          docente.Nombre,
          docente.Apellido,
          docente.Usuario.Email ?? "");
    }

    public List<DocenteDto> ObtenerActivos() {
      return _docenteRepository.ObtenerActivos().Select(ConvertirADto).ToList();
    }

    public ResultadoServicio<DocenteDto> ObtenerPorId(int id) {
      Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(id);
      if (docente is null || !docente.Activo)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.NoEncontrado,
            $"Docente con ID {id} no encontrado");

      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }

    public async Task<ResultadoServicio<DocenteDto>> Actualizar(int id, DocenteGuardarDTO dto) {
      Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(id);
      if (docente is null || !docente.Activo)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.NoEncontrado,
            $"Docente con ID {id} no encontrado");

      string? error = ValidarDatos(dto.Nombre, dto.Apellido, dto.Email);
      if (error is not null)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Invalido, error);

      if (!string.IsNullOrEmpty(dto.Password) && dto.Password.Length < 8)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Invalido,
            "La contraseña debe tener al menos 8 caracteres");

      string email = dto.Email.Trim().ToLowerInvariant();
      Usuario? otherUser = await _userManager.FindByEmailAsync(email);
      if (otherUser is not null && otherUser.Id != docente.UsuarioId)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.Conflicto,
            $"Ya existe un usuario con el email {email}");

      await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
          await _dbContext.Database.BeginTransactionAsync();
      docente.Nombre = dto.Nombre.Trim();
      docente.Apellido = dto.Apellido.Trim();
      docente.Usuario.Nombre = docente.Nombre;
      docente.Usuario.Apellido = docente.Apellido;
      docente.Usuario.Email = email;
      docente.Usuario.UserName = email;

      IdentityResult updateResult = await _userManager.UpdateAsync(docente.Usuario);
      if (!updateResult.Succeeded) {
        await transaction.RollbackAsync();
        return IdentityFailure(updateResult, email);
      }

      _docenteRepository.Actualizar(docente);
      await _dbContext.SaveChangesAsync();
      await transaction.CommitAsync();
      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }

    public async Task<ResultadoServicio<DocenteDto>> Eliminar(int id) {
      Docente? docente = _docenteRepository.ObtenerPorIdConUsuarioId(id);
      if (docente is null || !docente.Activo)
        return ResultadoServicio<DocenteDto>.Fallido(TipoResultado.NoEncontrado,
            $"Docente con ID {id} no encontrado");

      await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
          await _dbContext.Database.BeginTransactionAsync();
      docente.Activo = false;
      docente.Usuario.Activo = false;
      IdentityResult updateResult = await _userManager.UpdateAsync(docente.Usuario);
      if (!updateResult.Succeeded) {
        await transaction.RollbackAsync();
        return IdentityFailure(updateResult, docente.Usuario.Email ?? "");
      }

      _docenteRepository.Actualizar(docente);
      await _dbContext.SaveChangesAsync();
      await transaction.CommitAsync();
      return ResultadoServicio<DocenteDto>.Correcto(ConvertirADto(docente));
    }

    private static ResultadoServicio<DocenteDto> IdentityFailure(IdentityResult result, string email) {
      string errors = string.Join(" ", result.Errors.Select(item => item.Description));
      TipoResultado tipo = result.Errors.Any(item => item.Code.StartsWith("Duplicate", StringComparison.Ordinal))
          ? TipoResultado.Conflicto
          : TipoResultado.Invalido;
      return ResultadoServicio<DocenteDto>.Fallido(tipo,
          tipo == TipoResultado.Conflicto ? $"Ya existe un usuario con el email {email}" : errors);
    }

    private static string? ValidarDatos(string nombre, string apellido, string email) {
      if (string.IsNullOrWhiteSpace(nombre)) return "El nombre es obligatorio";
      if (string.IsNullOrWhiteSpace(apellido)) return "El apellido es obligatorio";
      if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.'))
        return "El email no es válido";
      return null;
    }
  }
}
