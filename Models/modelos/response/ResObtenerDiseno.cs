using Backappnutri.Entidades.Modelos;
using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResObtenerDiseno:ResBase
    {
        public string Nombre { get; set; }  
        public List<Diseno> Disenos { get; set; }
        public ResObtenerDiseno()
        {
            Disenos = new List<Diseno>();
        }
    }
}
