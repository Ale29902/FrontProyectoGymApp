using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using Newtonsoft.Json;

namespace FrontProyectoFit.Controllers
{
    public abstract class BaseController : Controller
    {
        protected readonly string BaseApiUrl = "https://appdemorutinas.azurewebsites.net/api";

        protected ActionResult CheckSession()
        {
            // Verificar si la sesión es inválida (cuando UsuarioID es null o <= 0)
            if (Session["UsuarioID"] == null || Convert.ToInt32(Session["UsuarioID"]) <= 0)
            {
                return RedirectToAction("Index", "Login");
            }
            return null;
        }

        protected ActionResult CheckSession2()
        {
            // Verificar sesión y rutina seleccionada
            if (Session["UsuarioID"] == null ||
                Convert.ToInt32(Session["UsuarioID"]) <= 0 ||
                Session["RutinaNombre"] == null)
            {
                return RedirectToAction("Index", "Login");
            }
            return null;
        }

        protected async Task<T> CallApiAsync<T>(string endpoint, object request = null, HttpMethod method = null)
        {
            method = method ?? HttpMethod.Post;

            try
            {
                using (var client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    HttpResponseMessage response;

                    if (method == HttpMethod.Post)
                    {
                        var jsonContent = new StringContent(
                            JsonConvert.SerializeObject(request ?? new { }),
                            Encoding.UTF8,
                            "application/json"
                        );
                        response = await client.PostAsync($"{BaseApiUrl}/{endpoint}", jsonContent);
                    }
                    else
                    {
                        response = await client.GetAsync($"{BaseApiUrl}/{endpoint}");
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<T>(responseContent);
                    }
                    else
                    {
                        HandleApiError(response.StatusCode);
                        return default(T);
                    }
                }
            }
            catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException)
            {
                ModelState.AddModelError("", "La operación tardó demasiado tiempo. Intente nuevamente.");
                return default(T);
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError("", "Error de conexión. Verifique su conexión a internet.");
                return default(T);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
                return default(T);
            }
        }

        protected void HandleApiError(HttpStatusCode statusCode)
        {
            switch (statusCode)
            {
                case HttpStatusCode.BadRequest:
                    ModelState.AddModelError("", "Datos inválidos. Verifique la información ingresada.");
                    break;
                case HttpStatusCode.Unauthorized:
                    ModelState.AddModelError("", "No tiene permisos para realizar esta acción.");
                    break;
                case HttpStatusCode.NotFound:
                    ModelState.AddModelError("", "Servicio no disponible. Contacte al administrador.");
                    break;
                case HttpStatusCode.Conflict:
                    ModelState.AddModelError("", "Conflicto en los datos. Es posible que ya exista un registro similar.");
                    break;
                case HttpStatusCode.InternalServerError:
                    ModelState.AddModelError("", "Error interno del servidor. Intente más tarde.");
                    break;
                default:
                    ModelState.AddModelError("", $"Error de comunicación ({(int)statusCode}). Intente más tarde.");
                    break;
            }
        }

        protected JsonResult ApiJsonResult(bool success, object data = null, string error = null, string message = null)
        {
            return Json(new
            {
                success = success,
                data = data,
                error = error,
                message = message
            }, JsonRequestBehavior.AllowGet);
        }
    }
}