using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FrontProyectoFit.Models.modelos.request
{
    public class ReqEliminarCategoria
    {
        public string NombreRutina { get; set; }
        public long ID_Usuario { get; set; }
        public string Categoria { get; set; }
        public string Subcategoria { get; set; }
    }
}