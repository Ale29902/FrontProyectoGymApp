using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Modelos
{
    public class Rutina
    {
        public long RutinaId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaModificacion { get; set; }
        public string Nivel { get; set; }
        public string Objetivo { get; set; } // Ejemplo: "Pérdida de peso", "Aumento de masa muscular"
        public int Duracion { get; set; } // Duración en semanas
        public int TotalEjercicios { get; set; } 
        public bool Activo { get; set; }
        public long UsuarioId { get; set; } // Relación con Usuario
        public int? duracionentrenamiento { get; set; }
        public DateTime? fechainicio { get; set; }
        public DateTime? fechacambiorutina { get; set; }


    }

}

