
using Backappnutri.Entidades.Response;
using FrontProyectoFit.Models.modelos.request;
using FrontProyectoFit.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace FrontProyectoFit.Controllers
{
    public class DetalesRutinaController : Controller
    { // ✅ CORREGIDO: Método para obtener rutinas vía AJAX
        //[HttpPost]
        //public async Task<ActionResult> ObtenerRutinas()
        //{
        //    if (Sesiones.ID_usuario <= 0)
        //    {
        //        return Json(new { success = false, error = "Sesión expirada" });
        //    }

        //    try
        //    {
        //        var model = await ObtenerRutinasDesdeAPI();

        //        // ✅ CORREGIDO: Devolver JSON para AJAX
        //        if (!string.IsNullOrEmpty(ViewBag.Error?.ToString()))
        //        {
        //            return Json(new
        //            {
        //                success = false,
        //                error = ViewBag.Error.ToString()
        //            });
        //        }

        //        return Json(new
        //        {
        //            success = true,
        //            rutinas = model.Rutina,
        //            mensaje = ViewBag.Mensaje?.ToString()
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            error = "Error al obtener rutinas: " + ex.Message
        //        });
        //    }
        //}

        //// ✅ CORREGIDO: Método privado para centralizar la lógica de API
        //private async Task<MenuPrincipalModel> ObtenerRutinasDesdeAPI()
        //{
        //    MenuPrincipalModel model = new MenuPrincipalModel();

        //    try
        //    {
        //        // ✅ CORREGIDO: Verificar que existe el ID de usuario
        //        if (Sesiones.ID_usuario <= 0)
        //        {
        //            ViewBag.Error = "Sesión inválida. Por favor, inicie sesión nuevamente.";
        //            return model;
        //        }

        //        var request = new ReqObtenerRutinas
        //        {
        //            ID_usuario = Sesiones.ID_usuario
        //        };

        //        var jsonContent = new StringContent(
        //            JsonConvert.SerializeObject(request), // ✅ Enviar el objeto completo
        //            Encoding.UTF8,
        //            "application/json"
        //        );

        //        using (var client = new HttpClient())
        //        {
        //            client.Timeout = TimeSpan.FromSeconds(30);

        //            // ✅ CORREGIDO: URL correcta para rutinas
        //            var response = await client.PostAsync("https://localhost:44351/api/Menu/Rutina/Mostrar", jsonContent);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var responseContent = await response.Content.ReadAsStringAsync();

        //                // ✅ DEBUG: Log de la respuesta
        //                System.Diagnostics.Debug.WriteLine($"Respuesta API Rutinas: {responseContent}");

        //                var res = JsonConvert.DeserializeObject<ResObtenerRutinas>(responseContent);

        //                if (res != null && res.respuesta)
        //                {
        //                    model.Rutina.Clear();

        //                    // ✅ CORREGIDO: Verificar que existen rutinas
        //                    if (res.Rutinas != null && res.Rutinas.Any())
        //                    {
        //                        foreach (var item in res.Rutinas)
        //                        {
        //                            Rutinas unarutina = new Rutinas
        //                            {
        //                                Nombre = item.Nombre ?? "Sin nombre",
        //                                Descripcion = item.Descripcion ?? "Sin descripción",
        //                                Objetivo = item.Objetivo ?? "Sin objetivo"
        //                            };
        //                            model.Rutina.Add(unarutina);
        //                        }

        //                        // ✅ DEBUG: Log del número de rutinas
        //                        System.Diagnostics.Debug.WriteLine($"Se cargaron {model.Rutina.Count} rutinas");
        //                    }
        //                    else
        //                    {
        //                        ViewBag.Mensaje = "No hay rutinas disponibles";
        //                        System.Diagnostics.Debug.WriteLine("No se encontraron rutinas en la respuesta");
        //                    }
        //                }
        //                else
        //                {
        //                    // ✅ CORREGIDO: Manejo de errores de la API
        //                    if (res?.errores != null && res.errores.Any())
        //                    {
        //                        ViewBag.Error = string.Join(", ", res.errores);
        //                    }
        //                    else
        //                    {
        //                        ViewBag.Error = "Error al obtener las rutinas del servidor";
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                // ✅ CORREGIDO: Manejo específico de códigos HTTP
        //                ViewBag.Error = ObtenerMensajeError(response.StatusCode);
        //                System.Diagnostics.Debug.WriteLine($"Error HTTP: {response.StatusCode}");
        //            }
        //        }
        //    }
        //    catch (TaskCanceledException ex)
        //    {
        //        ViewBag.Error = "La solicitud tardó demasiado tiempo. Intente nuevamente.";
        //        System.Diagnostics.Debug.WriteLine($"Timeout: {ex.Message}");
        //    }
        //    catch (HttpRequestException ex)
        //    {
        //        ViewBag.Error = "No se puede conectar con el servidor. Verifique su conexión a internet.";
        //        System.Diagnostics.Debug.WriteLine($"Error de red: {ex.Message}");
        //    }
        //    catch (JsonException ex)
        //    {
        //        ViewBag.Error = "Error al procesar la respuesta del servidor.";
        //        System.Diagnostics.Debug.WriteLine($"Error JSON: {ex.Message}");
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.Error = "Ocurrió un error inesperado. Contacte al administrador.";
        //        System.Diagnostics.Debug.WriteLine($"Error general: {ex.Message}");
        //    }

        //    return model;
        //}

    }
}
