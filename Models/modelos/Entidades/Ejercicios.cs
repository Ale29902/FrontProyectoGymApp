using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades
{
    public class Ejercicios
    {
        public long EjercicioId { get; set; }
        public long UsuarioId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string VideoURL { get; set; }
        public int Estado { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }



    }
}
