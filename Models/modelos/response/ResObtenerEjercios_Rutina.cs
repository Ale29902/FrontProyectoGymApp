using Backappnutri.Entidades.Modelos;
using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResObtenerRutina_Ejercicios : ResBase
    {
        public List<Rutina_Ejercicios> Ejercicios { get; set; }
        public ResObtenerRutina_Ejercicios()
        {
            Ejercicios = new List<Rutina_Ejercicios>();
        }
    }
}
