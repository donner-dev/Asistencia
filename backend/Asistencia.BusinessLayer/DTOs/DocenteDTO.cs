using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs;

public record DocenteDto(int Id, int UsuarioId, string Nombre, string Apellido, string Email);