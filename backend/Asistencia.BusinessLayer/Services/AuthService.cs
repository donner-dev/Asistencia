using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;

namespace Asistencia_BusinessLayer.Services {
  public class AuthService : IAuthService {

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;

    public AuthService(IUsuarioRepository usuarioRepository, IPasswordService passwordService, ITokenService tokenService) {
      _usuarioRepository = usuarioRepository;
      _passwordService = passwordService;
      _tokenService = tokenService;
    }

    //metodo declarado en interfaz 
    public LoginResponseDTO? Login(LoginDTO request) {
      string email = request.Email.Trim().ToLowerInvariant();

      Usuario? usuario = _usuarioRepository.ObtenerPorEmail(email);

      if (usuario == null) {
        return null;
      }

      if (usuario.Activo == false) {
        return null;
      }

      bool passwordCorrecta = _passwordService.Verificar(request.Password, usuario.PasswordHash);

      if (passwordCorrecta == false) {
        return null;
      }

      string token = _tokenService.GenerarToken(usuario);

      LoginResponseDTO respuesta = new LoginResponseDTO(
          usuario.Id,
          usuario.Nombre,
          usuario.Apellido,
          usuario.Email,
          usuario.Rol.ToString(),
          token
          
          );

      return respuesta;
    }
  }
}
