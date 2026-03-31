using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEliminarCliente
    {  
        public long? Id_Usuario { get; set; }
        public string username { get; set; } // ID del cliente a eliminar
   
    }
}
