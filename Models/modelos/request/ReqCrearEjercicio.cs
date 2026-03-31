using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqCrearEjercicio
    {
                 public long? Id_Usuario { get; set; } // ID del usuario que crea el ejercicio
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public string VideoURL { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public int Estado { get; set; } 

    }
}
