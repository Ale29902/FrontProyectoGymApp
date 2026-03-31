using Backappnutri.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqCrearRutina
    {
                        
        public long? Id_Usuario { get; set; }
        public string nombre { get; set; } // Nombre de la rutina
        public string descripcion { get; set; } // Descripción de la rutina
        public string objetivo { get; set; } // Objetivo de la rutina (ej. "Pérdida de peso", "Aumento de masa muscular")

        public string nivel { get; set; }
        public int? duracionentrenamiento { get; set; }
        public DateTime? fecha_inicio { get; set; }
        public DateTime? fecha_cambiorutina { get; set; }


    }
}
