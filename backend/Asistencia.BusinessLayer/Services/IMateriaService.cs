using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;
using Asistencia_BusinessLayer.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_BusinessLayer.Services {
  public interface IMateriaService {
 


    Task<List<MateriaDto>> ObtenerTodas();
    Task<MateriaDto?> ObtenerPorId(int id);
  }
}