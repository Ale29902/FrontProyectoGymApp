using ProyectoConc.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqCrearCliente
    {
        public long? Id_Usuario { get; set; } // ID del usuario que crea el cliente
        public string nombre { get; set; } // Nombre del cliente
        public string apellido1 { get; set; } // Primer apellido del cliente
        public string apellido2 { get; set; } // Segundo apellido del cliente
        public string email { get; set; } // Email del cliente
        public string username { get; set; } // Nombre de usuario del cliente
        public decimal? Peso { get; set; }
        public DateTime? Fecha_nacimiento { get; set; }
        public decimal? PorcentajeGrasa { get; set; }
        public decimal? Estatura { get; set; }
        public string Objetivo { get; set; }
        public string TipoEntrenamiento { get; set; }
        public string HistorialMedico { get; set; }

    }
}
