using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqCrearCategoria
    {
        public long? ID_Usuario { get; set; }
        public string NombreRutina { get; set; }
        public string  Categoria { get; set; }
        public string DescripcionCategoria { get; set; }
    }
}
