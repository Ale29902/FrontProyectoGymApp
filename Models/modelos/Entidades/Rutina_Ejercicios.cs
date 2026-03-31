using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Modelos
{
    public class Rutina_Ejercicios
    {

        public long RutinaId { get; set; }
        public long IdRutinaEjercicios { get; set; }
        public long Id_Ejercicios { get; set; }
        public long Id_Usuario { get; set; }
        public string Nombre_Ejercicio { get; set; }
        public int Orden { get; set; }
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Duracion { get; set; }
        public int Descanso { get; set; }
        public decimal peso { get; set; }
        public string Notas { get; set; }
        public string Descripcion { get; set; }
        public string VideoURL { get; set; }
        public string Categoria { get; set; }
        public string Subcategoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public int duracion { get; set; }
        public string notas { get; set; }
        public string notascliente { get; set; }
        public int OrdenEnGrupo { get; set; }
        public string DescripcionCategoria { get; set; }
    }
}
