using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services {
  public interface IAuthService {
   LoginResponseDTO? Login(LoginDTO logrequest);
    //auth sucedew cuando digo "Login ok", entonces necesito dar un login response, entonces esa funcion necesita recibir un loginRequest
  }
}
