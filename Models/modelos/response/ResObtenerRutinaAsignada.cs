using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Backappnutri.Entidades.Response
{
    public class ResObtenerRutinaAsignada : ResBase
    {
        public DatosRutinaAsignada datos { get; set; }
     
        public ResObtenerRutinaAsignada()
        {
           
            datos = new DatosRutinaAsignada();
        }

    }
    public class DatosRutinaAsignada
    {
        public DatosUsuarioPublico usuario { get; set; }
        public DatosRutinaCompleta rutina { get; set; }
 
        public DatosRutinaAsignada()
        {
            usuario = new DatosUsuarioPublico();
            rutina = new DatosRutinaCompleta();
        }
    }

    public class DatosUsuarioPublico
    {
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        // Datos físicos
        public decimal? Peso { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Estatura { get; set; }
        public decimal? PorcentajeGrasa { get; set; }

        // Datos de entrenamiento
        public string ObjetivosUsuario { get; set; }
        public string TipoEntrenamiento { get; set; }
        public DateTime? FechaAsignacion { get; set; }  // ← NUEVO
        public int? DuracionEjercicio { get; set; }  // ← NUEVO
        public string HistorialMedico { get; set; }
        public string NombreCompleto
        {
            get
            {
                return $"{Nombre} {Apellido1} {Apellido2}".Trim();
            }
        }
    }

    public class DatosRutinaCompleta
    {
        public long RutinaId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Nivel { get; set; }
        public string Objetivo { get; set; }
        public DateTime? FechaInicioEntrenamiento { get; set; }
        public int? DuracionEntrenamiento { get; set; }  // En minutos
        public DateTime? FechaCambioRutina { get; set; }
        public int TotalEjercicios { get; set; }
        public List<EjercicioRutina> Ejercicios { get; set; }

        public DatosRutinaCompleta()
        {
            Ejercicios = new List<EjercicioRutina>();
        }
    }

    public class EjercicioRutina
    {
        public long IdRutinaEjercicios { get; set; }
        public long Id_Ejercicios { get; set; }
        public string Nombre_Ejercicio { get; set; }
        public int Orden { get; set; }
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Descanso { get; set; }
        public decimal Peso { get; set; }
        public string Notas { get; set; }
        public string VideoURL { get; set; }
        public string Categoria { get; set; }
        public string CategoriaRutina { get; set; }
        public string Subcategoria { get; set; }
        public string DescripcionCategoria { get; set; }
        public string TipoElemento { get; set; }
        public string MusculoObjetivo { get; set; }
    }

    public class ResValidarLinkRutina : ResBase
    {
        public bool respuesta { get; set; }
        public List<Error> error { get; set; }
        public bool linkValido { get; set; }
        public string mensaje { get; set; }

        public ResValidarLinkRutina()
        {
            error = new List<Error>();
        }
    }
    public class DatosToken
    {
        public string Username { get; set; }
        public string RutinaNombre { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
