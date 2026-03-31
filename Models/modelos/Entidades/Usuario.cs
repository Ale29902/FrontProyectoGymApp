using Backappnutri.Entidades.Modelos;
using ProyectoConc.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ProyectoConc.Entidades.Modelos
{
    public class Usuario
    {
        public long UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Email { get; set; }
        public string Metas { get; set; }
        public long Id_Entrenador { get; set; }
        public string Username { get; set; }
        public string TokenAcceso { get; set; }
        public string Activo { get; set; }
        public string Contrasena { get; set; }
        public TipoUsuario tipo { get; set; }

  
        public decimal? Peso { get; set; }
        public decimal? Estatura { get; set; }  
        public decimal? PorcentajeGrasa { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public string Objetivo { get; set; }
        public string TipoEntrenamiento { get; set; }
        public string HistorialMedico { get; set; }


    }
}
