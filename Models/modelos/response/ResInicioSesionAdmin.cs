using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoConc.Entidades.Response
{
    public class ResInicioSesionAdmin:ResBase
    {
        public long? UsuarioId { get; set; }
        public int Tipo { get; set; }

    }
}
