using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FrontProyectoFit.Models
{
    public class MenuPrincipalModel
    {
        public List<Rutinas> Rutina { get; set; }
        public List<Ejercicios> Ejercicios { get; set; }
        public List<Clientes> Clientes { get; set; }

       
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string NombreOriginal { get; set; }

        [StringLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres")]
        public string Descripcion { get; set; }

        public decimal? PorcentajeGrasa { get; set; }
      
        public string TipoEntrenamiento { get; set; }
        public string HistorialMedico { get; set; }
        public string Objetivo { get; set; }

        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string UsuarioOriginal { get; set; }

        public string Categoria { get; set; }
        public decimal? Peso { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Estatura { get; set; }

        public string MusculoObjetivo { get; set; }

        
        public string VideoURL { get; set; }

        
        public string Apellido1 { get; set; }

       
        public string Apellido2 { get; set; }

      
        [Display(Name = "Nombre de Usuario")]
        [StringLength(30, ErrorMessage = "El nombre de usuario no puede exceder 30 caracteres")]
        [RegularExpression(@"^[a-zA-Z0-9_]+$", ErrorMessage = "El usuario solo puede contener letras, números y guiones bajos")]
        public string Usuario { get; set; }

        [Display(Name = "Correo Electrónico")]
        [EmailAddress(ErrorMessage = "Debe ser un email válido")]
        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        public string Email { get; set; }
        public string Nivel { get; set; }
        public int? DuracionEntrenamiento { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaCambioRutina { get; set; }

        public MenuPrincipalModel()
        {
            Rutina = new List<Rutinas>();
            Ejercicios = new List<Ejercicios>();
            Clientes = new List<Clientes>();
        }
    }

    public class Clientes
    {
        public string Nombre { get; set; }
        public string Apellido1 { get; set; }
        public string Apellido2 { get; set; }
        public string Usuario { get; set; }
        public string Email { get; set; }
        public decimal? Peso { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public decimal? Estatura { get; set; }
        public decimal? PorcentajeGrasa { get; set; }
        public string Objetivo { get; set; }
        public string TipoEntrenamiento { get; set; }
        public string HistorialMedico { get; set; }
    }

    public class Rutinas
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Objetivo { get; set; }
        public string Nivel { get; set; }
        public int? DuracionEntrenamiento { get; set; }
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaCambioRutina { get; set; }

    }

    public class Ejercicios
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Categoria { get; set; }
        public string MusculoObjetivo { get; set; }
        public string VideoURL { get; set; }

    }
}