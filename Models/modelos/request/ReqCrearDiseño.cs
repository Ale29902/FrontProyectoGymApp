using Backappnutri.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqCrearDiseno
    {
        public string Nombre { get; set; }
        public string ImagenUrl { get; set; }
        public string ColorPrincipal { get; set; }
        public string ColorSecundario { get; set; }
        public string Fuente { get; set; }

       
    }
}
