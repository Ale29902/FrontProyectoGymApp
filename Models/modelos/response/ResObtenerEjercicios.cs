using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResObtenerEjercicios:ResBase
    {
        public List<Ejercicios> Ejercicios { get; set; }
        public ResObtenerEjercicios()
        {
            Ejercicios = new List<Ejercicios>();
        }
    }
}
