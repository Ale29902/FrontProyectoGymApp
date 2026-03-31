using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqCrearSubCategoria
    {
        public long? ID_Usuario { get; set; }
        public string NombreRutina { get; set; }
        public string Categoria { get; set; }
        public string SubCategoria { get; set; }
        public string DescripcionCategoria { get; set; }
    }
}
