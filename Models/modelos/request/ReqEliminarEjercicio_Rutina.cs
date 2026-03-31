using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEliminarEjercicio_Rutina
    {
        public string nombrerutina { get; set; }
        public string nombreEjercicio { get; set; }
        public string Subcategoria { get; set; }
        public int ordenEnGrupo { get; set; }
        public bool? eliminarEjerciciosAsociados { get; set; }
        public int? orden { get; set; }
        public string categoria { get; set; }
        public long? ID_usuario { get; set; }
    }
}
