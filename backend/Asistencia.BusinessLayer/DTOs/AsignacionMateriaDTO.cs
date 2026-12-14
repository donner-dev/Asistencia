using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.DTOs;

public record AsignacionMateriaDto(
    int Id,
    int Curso,
    int MateriaId,
    string MateriaNombre,
    int DocenteId,
    string DocenteNombre,
    string DocenteApellido);