using FrontProyectoFit.Models;
using Newtonsoft.Json;
using ProyectoConc.Entidades.Request;
using ProyectoConc.Entidades.Response;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace FrontProyectoFit.Controllers
{
    public class LoginController : BaseController  // HEREDAR DE BaseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            if (Session["UsuarioID"] != null && Convert.ToInt32(Session["UsuarioID"]) > 0)
            {
                return RedirectToAction("Index", "MenuPrincipal");
            }
            return View(new LoginModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Por favor, corrija los errores en el formulario.");
                return View("Index", model);
            }

            try
            {
                var req = new ReqInicioSesionAdmin
                {
                    Email = model.Email,
                    Contrasena = model.Contrasena
                };

                // USAR CallApiAsync del BaseController
                var res = await CallApiAsync<ResInicioSesionAdmin>("InicioSesion", req);
                res.respuesta=true;
                if (res?.respuesta == true)
                {
                    // Login exitoso
                    Session["UsuarioID"] = res.UsuarioId;
                   
                    return RedirectToAction("Index", "MenuPrincipal");
                }
                else
                {
                    // Manejar errores
                    if (res?.errores != null && res.errores.Any())
                    {
                        foreach (var error in res.errores)
                        {
                            string mensaje = TraducirCodigoError(error.ErrorCode, error.Message);
                            ModelState.AddModelError("", mensaje);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Credenciales incorrectas. Por favor, verifique su email y contraseña.");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en login: {ex.Message}");
                ModelState.AddModelError("", "Ha ocurrido un error al intentar iniciar sesión. Intente nuevamente.");
            }

            return View("Index", model);
        }

        private string TraducirCodigoError(int codigoError, string mensajeOriginal)
        {
            switch (codigoError)
            {
                case 1:
                    return "El usuario no existe. Verifique su email.";
                case 2:
                    return "Contraseña incorrecta. Intente nuevamente.";
                case 7:
                    return "Error de conexión con el servidor. Intente más tarde.";
                default:
                    return !string.IsNullOrEmpty(mensajeOriginal)
                        ? mensajeOriginal
                        : "Error desconocido. Intente nuevamente.";
            }
        }
    }
}