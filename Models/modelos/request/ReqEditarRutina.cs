using Backappnutri.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEditarRutina
    {
        public long? ID_usuario { get; set; }
        public string Nombre { get; set; } // Nombre de la rutina
        public string Descripcion { get; set; } // Descripción de la rutina
        public string Objetivo { get; set; } // Objetivo de la rutina (ej. "Pérdida de peso", "Aumento de masa muscular")\
        public string nombre2 { get; set; }
        public string Nivel { get; set; }
        public int? Duracion { get; set; }
        public int? duracionentrenamiento { get; set; }
        public DateTime? fecha_inicio { get; set; }
        public DateTime? fecha_cambiorutina { get; set; }
    }
}