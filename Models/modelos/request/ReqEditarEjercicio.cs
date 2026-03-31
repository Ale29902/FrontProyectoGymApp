using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Request
{
    public  class ReqEditarEjercicio
    {
        public long? Id_Usuario { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string VideoURL { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public int Estado { get; set; } // 0: Inactivo, 1: Activo
        public string nombre2 { get; set; }
      
    }
}
