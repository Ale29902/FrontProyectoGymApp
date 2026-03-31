using ProyectoConc.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public class ReqEditarCliente


    {
        public string username2 { get; set; }
        
        public long? Id_Usuario { get; set; }
        public string nombre { get; set; }
        public string apellido1 { get; set; }
        public string apellido2 { get; set; }
        public string email { get; set; }
        public string activo { get; set; } // Indica si el cliente está activo o no
        public string username { get; set; }
        public decimal? peso { get; set; }
        public DateTime? Fecha_nacimiento { get; set; }
        public decimal? Estatura { get; set; }
        public decimal? PorcentajeGrasa { get; set; }
        public string Objetivo { get; set; }
        public string TipoEntrenamiento { get; set; }
        public string HistorialMedico { get; set; }
    }
}
