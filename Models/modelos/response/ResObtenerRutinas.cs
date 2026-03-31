using Backappnutri.Entidades.Modelos;
using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResObtenerRutinas:ResBase
    {
        public List<Rutina> Rutinas { get; set; }
        public ResObtenerRutinas()
        {
            Rutinas = new List<Rutina>();
        }
    }
}
