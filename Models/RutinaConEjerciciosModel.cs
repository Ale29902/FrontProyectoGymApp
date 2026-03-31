using FrontProyectoFit.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace FrontProyectoFit.Models
{
    public class RutinaConEjerciciosModel
    {
        public long? RutinaId { get; set; }
        public long? Id_Usuario { get; set; }
        public long? IdRutinaEjercicios { get; set; }
        [Required]
        public string NombreRutina { get; set; }
        public string DescripcionRutina { get; set; }
        public string ObjetivoRutina { get; set; }
        public string NombreEjercicio { get; set; }
        public List<Ejercicios> Ejercicios { get; set; }
        public int Orden { get; set; }
        public int NuevoOrden { get; set; } 
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Duracion { get; set; }
        public int Descanso { get; set; }
        public decimal peso { get; set; }
        public string Notas { get; set; }
        public string username { get; set; }
   
        public string Descripcion { get; set; }
        public string VideoURL { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public string Subcategoria { get; set; }
        public int OrdenEnGrupo { get; set; } 
        public string DescripcionCategoria { get; set; }
        public int nuevoOrdenEnGrupo { get; set; }
        public string nuevaCategoria { get; set; }
        public string nuevaSubcategoria { get; set; }
        public string nuevaDescripcionCategoria { get; set; }
        public string NotasCliente { get; set; }
        public bool eliminarEjerciciosAsociados { get; set; } // Para eliminar ejercicios asociados
        public RutinaConEjerciciosModel()
        {
            Ejercicios = new List<Ejercicios>();
        }
    }

    // Clase para ejercicios individuales
    public class EjerciciosDisponible
    {
        public long? Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public string VideoURL { get; set; }
    }

    // Clase para ejercicios dentro de una rutina - CORREGIDA para compatibilidad completa
    public class Rutina_Ejercicios
    {
        public long? Id { get; set; }

        // Propiedad principal para el nombre del ejercicio
        public string Nombre_Ejercicio { get; set; }

        // Propiedad de compatibilidad para el frontend que espera 'Nombre'
        public string Nombre
        {
            get => Nombre_Ejercicio;
            set => Nombre_Ejercicio = value;
        }

        public int Orden { get; set; }
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Descanso { get; set; }
        public decimal peso { get; set; }
        public string Notas { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string Subcategoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public string VideoURL { get; set; }
        public int OrdenEnGrupo { get; set; }
        public string DescripcionCategoria { get; set; }
    }

    public class usuario
    {
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Usuario { get; set; }
        public string Email { get; set; }
        public string NombreCompleto
        {
            get
            {
                return $"{Nombre} {Apellido1} {Apellido2}".Trim();
            }
        }
    }

    // Clase para la respuesta del servicio
    public class EjerciciosRutinaResponse
    {
        public List<EjercicioRutinaDto> Ejercicios { get; set; }

        public EjerciciosRutinaResponse()
        {
            Ejercicios = new List<EjercicioRutinaDto>();
        }
    }

    // DTO que viene del servicio
    public class EjercicioRutinaDto
    {
        public string Nombre_Ejercicio { get; set; }
        public int Orden { get; set; }
        public int Series { get; set; }
        public int Repeticiones { get; set; }
        public int Descanso { get; set; }
        public decimal peso { get; set; }
        public string Notas { get; set; }
        public string Descripcion { get; set; }
        public string VideoURL { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }
    }
}

// Mapeo ACTUALIZADO para el controlador - CORREGIDO
public static class EjercicioMapper
{
    public static List<Rutina_Ejercicios> MapearEjercicios(EjerciciosRutinaResponse response)
    {
        if (response?.Ejercicios == null)
            return new List<Rutina_Ejercicios>();

        return response.Ejercicios.Select(ejercicio => new Rutina_Ejercicios
        {
            // CORREGIDO: Asegurar que ambas propiedades estén disponibles
            Nombre_Ejercicio = ejercicio.Nombre_Ejercicio ?? "Sin nombre",
            Orden = ejercicio.Orden,
            Series = ejercicio.Series,
            Repeticiones = ejercicio.Repeticiones,
            Descanso = ejercicio.Descanso,
            peso = ejercicio.peso,
            Notas = ejercicio.Notas ?? "",
            Descripcion = ejercicio.Descripcion ?? "",
            // CLAVE: Asegurar que VideoURL se mapee correctamente
            VideoURL = !string.IsNullOrEmpty(ejercicio.VideoURL) ? ejercicio.VideoURL : "",
            Categoria = ejercicio.Categoria ?? "",
            MusculoObjetivo = ejercicio.MusculoObjetivo ?? ""
        }).OrderBy(e => e.Orden).ToList();
    }

    // Método adicional para debugging
    public static void LogearEjercicio(Rutina_Ejercicios ejercicio)
    {
        System.Diagnostics.Debug.WriteLine($"Ejercicio mapeado:");
        System.Diagnostics.Debug.WriteLine($"  - Nombre_Ejercicio: '{ejercicio.Nombre_Ejercicio}'");
        System.Diagnostics.Debug.WriteLine($"  - Nombre: '{ejercicio.Nombre}'");
        System.Diagnostics.Debug.WriteLine($"  - VideoURL: '{ejercicio.VideoURL}'");
        System.Diagnostics.Debug.WriteLine($"  - Categoria: '{ejercicio.Categoria}'");
    }
}