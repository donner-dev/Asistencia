using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Asistencia_DataAccessLayer.Models {
    public class AsistenciaClase : RegistroAsistencia {

        //DATO: EF CORE no soporta herencia de tablas. no me quiere.
        //ef core es racista con las clases.
        //pero parece q si pongo el atributo [key] en la clase base, EF core me hace caso
        //public int IdAsistenciaClase { get; set; }
        public int AsignacionMateriaId { get; set; } //FK no sea bobo ef core dale
        public AsignacionMateria AsignacionMateria { get; set; } = null!;

        // Campos para Tardanza y Retiro (iguales que AsistenciaDiaria)
        public bool Tardanza { get; set; } = false;
        public TimeOnly? HoraIngreso { get; set; }    // solo si llegó tarde
        public TimeOnly? HoraRetiro { get; set; }     // solo si se fue antes
        public string? MotivoRetiro { get; set; }     // solo si se fue antes
    }
}
