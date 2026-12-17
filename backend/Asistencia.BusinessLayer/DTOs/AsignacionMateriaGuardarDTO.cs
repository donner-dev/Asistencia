using System;
using System.Collections.Generic;
using System.Text;
namespace Asistencia_BusinessLayer.DTOs;

public record AsignacionMateriaGuardarDto(int Curso, int MateriaId, int DocenteId);