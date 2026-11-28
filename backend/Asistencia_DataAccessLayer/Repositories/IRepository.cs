using System;
using System.Collections.Generic;
using System.Text;
// el repositorio es la clase que HABLA con la base para una entidad. (CRUD)
// get all , get id, add, update, delete. 

//si hago un generico acá puedo usar los mismos 5 metodos para cada entidad. (no hace falta hacer un repositorio para cada entidad, salvo q tenga metodos especiales
//Repository<Materia> repoMaterias = new Repository<Materia>(dbContext);
//los repos que necesitan consultas epspeciales  (por ej tema asistencias) HEREDAN de ete y agregan losuyo. just according to keikaku
namespace Asistencia_DataAccessLayer.Repositories {
  public interface IRepository<T> where T : class //omg restriccion de tipo hiii.  only class not struct or anthing else
    { //aca defino los metodos genericos
    Task<T?> ObtenerPorId(int id);    //task es asincrono. devuelve un task q hay que awaitear (???
    Task<List<T>> ObtenerTodos();
    Task<T> Agregar(T entidad);
    void Actualizar(T entidad); // a pq vo no so sincrono e
    Task Guardar();

    }
}
