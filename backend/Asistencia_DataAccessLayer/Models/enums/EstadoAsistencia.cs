using System;
using System.Collections.Generic;
using System.Text;

namespace Asistencia_DataAccessLayer.Models.enums {
    public enum EstadoAsistencia {
        Presente,
        Ausente,
        Tardanza,
        TardanzaJustificada,
        AusenteJustificado,
        Retirado,
        ClaseSinDocente
    }
}
