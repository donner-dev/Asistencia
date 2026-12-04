using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Models;
using Asistencia_DataAccessLayer.Repositories;
using Asistencia_BusinessLayer.DTOs;

namespace Asistencia_BusinessLayer.Services {
  public class MateriaService : IMateriaService {
    //pide las materias del repo y las hace DTOs
    // si hay mas reglas irian aca (finnicky details and limitations)

    private readonly IRepository<Materia> _materiaRepository; //se usa solo aca y no van a hacerse mas materias, x eso readonly
    //nadie fuera de esta clase puede ( o deberia) usar el service._materias nicambiarlo
    public MateriaService(IRepository<Materia> materiaRepository) { //lo que necesito para funcionar: el repo materia (obio interfaz)
      _materiaRepository = materiaRepository;
      //yo lo que hago acá es decirle a la clase que el repo de materias que le pasen va a ser el que use para todo
    }


    public List<MateriaDto> ObtenerTodas() {
      List<Materia> materias = _materiaRepository.ObtenerTodos();

      List<MateriaDto> resultado = new List<MateriaDto>();

      foreach (Materia materia in materias) {
        MateriaDto dto = new MateriaDto(materia.Id, materia.Nombre);
        resultado.Add(dto);
      }

      return resultado;
    }

    public MateriaDto? ObtenerPorId(int id) {
      Materia? materia = _materiaRepository.ObtenerPorId(id);

      if (materia == null) {
        return null;
      }

      MateriaDto dto = new MateriaDto(materia.Id, materia.Nombre);
      return dto;
    }

  }
}
