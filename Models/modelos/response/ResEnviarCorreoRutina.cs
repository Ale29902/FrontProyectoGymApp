using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResEnviarCorreoRutina:ResBase
    {
        public string mensaje { get; set; }
        public string linkGenerado { get; set; }

        public ResEnviarCorreoRutina()
        {
            errores = new List<Error>();
        }
    }
}