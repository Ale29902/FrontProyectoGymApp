using FrontProyectoFit.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace FrontProyectoFit.Models
{
    public class RutinaPublicaModel
    {
        public ClientePublico Cliente { get; set; }
        public RutinaCompleta Rutina { get; set; }
        public string Token { get; set; }
    }

    public class ClientePublico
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

        public string NombreCompleto => $"{Nombre} {Apellido1} {Apellido2}".Trim();
    }

    public class RutinaCompleta
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Nivel { get; set; }
        public string Objetivo { get; set; }
        public int TotalEjercicios { get; set; }
        public DateTime? FechaInicioEntrenamiento { get; set; }
        public int? DuracionEntrenamiento { get; set; }  // En minutos
        public DateTime? FechaCambioRutina { get; set; }  // NUEVA
        public List<EjercicioPublico> Ejercicios { get; set; }
    }

    public class EjercicioPublico
    {
        public string Nombre { get; set; }
        public int Orden { get; set; }
        public string TipoElemento { get; set; }  // "EJERCICIO" o "CATEGORIA"

        // Datos de categorización en la rutina
        public string CategoriaRutina { get; set; }
        public string Subcategoria { get; set; }
        public string DescripcionCategoria { get; set; }

        // Parámetros
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Descanso { get; set; }
        public decimal? Peso { get; set; }
        public string Notas { get; set; }

        // Info del ejercicio base
        public string VideoURL { get; set; }
        public string Categoria { get; set; }  // Categoría del ejercicio (Fuerza, Cardio)
        public string MusculoObjetivo { get; set; }

    }
}