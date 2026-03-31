using Backappnutri.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEliminarRutina
    {
     
        public string Nombre { get; set; } // Nombre de la rutina a eliminar
        public long? Id_Usuario { get; set; }

    }
}
