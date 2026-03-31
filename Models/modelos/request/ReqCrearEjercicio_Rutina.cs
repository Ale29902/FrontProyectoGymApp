using Backappnutri.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
  
        public class ReqCrearEjercicio_Rutina
        {
            public string NombreRutina { get; set; }
            public string Nombre_Ejercicio { get; set; }
            public long ID_Usuario { get; set; }
            public string Categoria { get; set; }
            public string subcategoria { get; set; }  // OJO: minúscula
            public string DescripcionCategoria { get; set; }
            public int ordenEnGrupo { get; set; }  // OJO: minúscula
            public int Series { get; set; }
            public int Repeticiones { get; set; }
            public int Duracion { get; set; }
            public int Descanso { get; set; }
            public decimal peso { get; set; }  // OJO: minúscula
            public string Notas { get; set; }
            public string NotasCliente { get; set; }
        }

    }

