using Backappnutri.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEditarEjercicio_Rutina
    {
        public int nuevoOrden { get; set; }
        public int series { get; set; }
        public int repeticiones { get; set; }
        public int descanso { get; set; }
        public decimal peso { get; set; }
        public int ordenEnGrupo { get; set; } // OBLIGATORIO

        // NUEVOS VALORES para categorías
        public string nuevaCategoria { get; set; }
        public string nuevaSubcategoria { get; set; }
        public string nuevaDescripcionCategoria { get; set; }

        // NUEVOS VALORES para ejercicios
        public int? nuevoOrdenEnGrupo { get; set; }
        public int duracion { get; set; }
        public string notas { get; set; }
        public string notascliente { get; set; }
        public string categoria { get; set; }
        public string subcategoria { get; set; }
        public string nombreRutina { get; set; }
        public string nombreEjercicio { get; set; }
        public int ordenActual { get; set; }
        public long? ID_usuario { get; set; }

    }
}
