using ProyectoConc.Entidades.Modelos;
using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResObtenerClientes:ResBase
    {
        public List<Usuario> Clientes { get; set; }
        public ResObtenerClientes()
        {
            Clientes = new List<Usuario>();
        }
    }
}
