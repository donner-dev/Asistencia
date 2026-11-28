using Asistencia_DataAccessLayer.Models.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {

  //seria
  //ESTE docente da ESTA materia a ESTE curso
  //DOCENTE + MATERIA + ANIOCURSO(enum) ?

  public class AsignacionMateria {
    public int Id { get; set; }
    public bool Activo { get; set; } = true;

    public AnioCurso Curso { get; set; }
    //____________

    public int MateriaId { get; set; } //FK lo q guardo. Es la q va como columna en la bd, solo texto. Sino no hay donde guardar el vinculo
    public Materia Materia { get; set; } = null!;     //no soy una columna de la bd. soy una comodidad para hacer asignacionMateria.Materia.Nombre cuando lo necesite. es un atajito nomas.


    //____________
    public int DocenteId { get; set; } //FK
    public Docente Docente { get; set; } = null!;





    //ej asignacionMateria

    //db.AsignacionesMateria.Add(new AsignacionMateria {
    //Curso = AnioCurso.Tercero,
    //MateriaId = 1,   (ingles)
    //DocenteId = 5    (profe pepe)
    //});


    //y si la quiero leer:
    //var asignaciones = await db.AsignacionesMateria
    //.Include (a=>a.Materia)
    //.ToListAsync();


    //var nombre = asignaciones[0].Materia.Nombre; //matematica, morrrrr

  }
}
