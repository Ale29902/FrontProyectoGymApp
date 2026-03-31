using Backappnutri.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Modelos
{
    public class Diseno
    {
        public TipoDiseno tipo { get; set; }
        public long DisenoId { get; set; }
        public long UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string ImagenUrl { get; set; }
        public string ColorPrincipal { get; set; }
        public string ColorSecundario { get; set; }
        public string Fuente { get; set; }
   
    }
}
