using back.Enums;
using Backappnutri.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoConc.Entidades.Response
{
    public class ResBase
    {
        public bool respuesta { get; set; }
        public List<Error> errores { get; set; }
        public string mensaje { get; set; }
    }
}
