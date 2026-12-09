using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_BusinessLayer.Common;
using Asistencia_BusinessLayer.DTOs;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;





namespace Asistencia_BusinessLayer.Services {
  public class UsuarioService : IUsuarioService{

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordService _passwordService;
    //constructor que inyecta el repositorio de usuarios y el servicio de password
    public UsuarioService(IUsuarioRepository usuarioRepository, IPasswordService passwordService) {
      _usuarioRepository = usuarioRepository;
      _passwordService = passwordService;
    }


    public ResultadoServicio<string> RestablecerPassword
      (int usuarioId, CambiarPasswordDto dto) 
      {       // Implementación del método para restablecer la contraseña
      //quien usuario?
          Usuario? usuario = _usuarioRepository.ObtenerPorId(usuarioId);
      //hay usuario?
      if (usuario == null) {
        return ResultadoServicio<string>.Fallido(TipoResultado.NoEncontrado, "Usuario no encontrado.");
      }
      //si no existe o es muy corta:
      if (dto.NuevaPassword == null || dto.NuevaPassword.Length < 8) {
        return ResultadoServicio<string>.Fallido(TipoResultado.Invalido, "La nueva contraseña debe tener al menos 8 caracteres.");
      }
      //para esto agregamos el passwordservice hehe pq hay que hashiarla pues
      usuario.PasswordHash = _passwordService.Hashear(dto.NuevaPassword);

      //terminamos
      _usuarioRepository.Actualizar(usuario);
      _usuarioRepository.Guardar();


      // Aquí iría la lógica para validar el usuario, cambiar la contraseña y devolver el resultado
      return ResultadoServicio<string>.Correcto("Contraseña actualizada correctamente.");
       }
  }
}
