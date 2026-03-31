using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FrontProyectoFit.Models
{
   
        
        public class LoginModel
        {
            [Required(ErrorMessage = "El Email es obligatorio")]
            [Display(Name = "Email")]
            public string Email { get; set; }

            [Required(ErrorMessage = "La contraseña es obligatoria")]
            [Display(Name = "Contraseña")]
            [DataType(DataType.Password)]
            public string Contrasena { get; set; }
        }

    
}
