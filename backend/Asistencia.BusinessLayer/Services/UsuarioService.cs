using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Asistencia_BusinessLayer.Services {
  public class UsuarioService : IUsuarioService {
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly UserManager<Usuario> _userManager;

    public UsuarioService(IUsuarioRepository usuarioRepository, UserManager<Usuario> userManager) {
      _usuarioRepository = usuarioRepository;
      _userManager = userManager;
    }

    public async Task<ResultadoServicio<string>> RestablecerPasswordAsync(int usuarioId, CambiarPasswordDto dto) {
      Usuario? usuario = _usuarioRepository.ObtenerPorId(usuarioId);
      if (usuario is null)
        return ResultadoServicio<string>.Fallido(TipoResultado.NoEncontrado, "Usuario no encontrado.");

      if (string.IsNullOrWhiteSpace(dto.NuevaPassword) || dto.NuevaPassword.Length < 8)
        return ResultadoServicio<string>.Fallido(TipoResultado.Invalido, "La nueva contraseña debe tener al menos 8 caracteres.");

      string token = await _userManager.GeneratePasswordResetTokenAsync(usuario);
      IdentityResult result = await _userManager.ResetPasswordAsync(usuario, token, dto.NuevaPassword);
      if (!result.Succeeded) {
        string errors = string.Join(" ", result.Errors.Select(error => error.Description));
        return ResultadoServicio<string>.Fallido(TipoResultado.Invalido, errors);
      }

      return ResultadoServicio<string>.Correcto("Contraseña actualizada correctamente.");
    }
  }
}
