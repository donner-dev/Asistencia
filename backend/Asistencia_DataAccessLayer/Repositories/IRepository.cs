using System;
using System.Collections.Generic;
using System.Text;
using Asistencia_DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
// el repositorio es la clase que HABLA con la base para una entidad. (CRUD)
// get all , get id, add, update, delete. 

//si hago un generico acá puedo usar los mismos 5 metodos para cada entidad. (no hace falta hacer un repositorio para cada entidad, salvo q tenga metodos especiales
//Repository<Materia> repoMaterias = new Repository<Materia>(dbContext);
//los repos que necesitan consultas epspeciales  (por ej tema asistencias) HEREDAN de ete y agregan losuyo. just according to keikaku

namespace Asistencia_DataAccessLayer.Repositories {
  public interface IRepository<T> where T : class //omg restriccion de tipo hiii.  only class not struct or anthing else
    {

 
    
    
    
    //aca defino los metodos genericos
    Task<T?> ObtenerPorId(int id);    //task es asincrono. devuelve un task q hay que awaitear
    Task<List<T>> ObtenerTodos();
    void Agregar(T entidad); 
    void Actualizar(T entidad);   //estos dos cambian data en memoria, asi que no son async. (no van a BD)
    
   //no hay ELIMINAR porque se decidió hacer baja lógica, y que el Service se encargue de gestionar eso segun corresponda (ej baja de docente implica baja de usuario_docente)
    Task Guardar();  //equivale al SaveChanges() de EF


    //como se cuando algo es async o no?
    //Task(async) si va a la BD, void si solo 'anota en memoria' pq uno lleva tiempo y el otro es instantaneo
    //si tiene que ir a consultar algo a"otro lado" sabes que va a tardar. En general nunca queres tapar el hilo.

  }
}
