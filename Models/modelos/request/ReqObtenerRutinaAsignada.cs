using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqObtenerRutinaAsignada
    {
        public string Username { get; set; }
        public string RutinaNombre { get; set; }
        public string Token { get; set; } // Token opcional para validar la solicitud
    }

}

