using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEnviarCorreoRutina
    {
        public string Username { get; set; }
        public string RutinaNombre { get; set; }
        public long? ID_usuario { get; set; }
    }
}
