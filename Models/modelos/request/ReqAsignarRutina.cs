using ProyectoConc.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public  class ReqAsignarRutina
    {
        public long? Id_Usuario { get; set; }
        public string Username { get; set; } // ID del cliente al que se le asignará la rutina
        public string RutinaNombre { get; set; } // ID de la rutina que se asignará al cliente
        public string Notas { get; set; }
    }
}
