using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models.enums {
  public enum EstadoAsistencia {
    Presente,
    Ausente,
    AusenteJustificado
  }
}
//An enum is a special "class" that represents a group of constants (unchangeable/read-only variables).

//To create an enum, use the enum keyword (instead of class or interface), and separate the enum items with a comma:
