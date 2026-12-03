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

    private readonly IRepository<Materia> _materias; //se usa solo aca y no van a hacerse mas materias, x eso readonly
    //nadie fuera de esta clase puede ( o deberia) usar el service._materias nicambiarlo
    public MateriaService(IRepository<Materia> materias) { //lo que necesito para funcionar: el repo materia (obio interfaz)
      _materias = materias;
      //yo lo que hago acá es decirle a la clase que el repo de materias que le pasen va a ser el que use para todo
    }



    public async Task<List<MateriaDto>> ObtenerTodas() {
      var materias = await _materias.ObtenerTodos();

      var resultado = new List<MateriaDto>();   // para ir llenando

      foreach (var materia in materias)        
      {
        var dto = new MateriaDto(materia.Id, materia.Nombre);   // armo DTO
        resultado.Add(dto);                                
      }

      return resultado;
    }

    //acordate que siempre que busques algo por id, puede no existir
    public async Task<MateriaDto?> ObtenerPorId(int id) {
      var materia = await _materias.ObtenerPorId(id);
      if (materia ==
        
        null) { return null; } //aca no throweamos exception. solo asemo serbisio
      //todo lo que sea dar un codigo de respuesta o exception (404) estrabajo de controller.
      var materiadto = new MateriaDto(materia.Id, materia.Nombre);
      return materiadto;


    }

  }
}
