using System;
using System.Collections.Generic;
using System.Text;
namespace Asistencia_BusinessLayer.DTOs;

public record DocenteGuardarDTO(string Nombre, string Apellido, string Email, string? Password);