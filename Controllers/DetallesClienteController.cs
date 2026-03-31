
using Backappnutri.Entidades.Request;
using Backappnutri.Entidades.Response;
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
    public class DetallesClienteController : Controller
    {
        //[HttpPost]
        //public async Task<ActionResult> ObtenerClientes()
        //{
        //    if (Sesiones.ID_usuario <= 0)
        //    {
        //        return Json(new { success = false, error = "Sesión expirada" });
        //    }

        //    try
        //    {
        //        var model = await ObtenerClientesDesdeAPI();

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
        //            clientes = model.Clientes,
        //            mensaje = ViewBag.Mensaje?.ToString()
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new
        //        {
        //            success = false,
        //            error = "Error al obtener clientes: " + ex.Message
        //        });
        //    }
        //}

        //// ✅ CORREGIDO: Método privado para obtener clientes
        //private async Task<MenuPrincipalModel> ObtenerClientesDesdeAPI()
        //{
        //    MenuPrincipalModel model = new MenuPrincipalModel();

        //    try
        //    {
        //        if (Sesiones.ID_usuario <= 0)
        //        {
        //            ViewBag.Error = "Sesión inválida. Por favor, inicie sesión nuevamente.";
        //            return model;
        //        }

        //        var request = new ReqObtenerClientes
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

        //            var response = await client.PostAsync("https://localhost:44351/api/Menu/Cliente/Mostrar", jsonContent);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var responseContent = await response.Content.ReadAsStringAsync();

        //                // ✅ DEBUG: Log de la respuesta
        //                System.Diagnostics.Debug.WriteLine($"Respuesta API Clientes: {responseContent}");

        //                var res = JsonConvert.DeserializeObject<ResObtenerClientes>(responseContent);

        //                if (res != null && res.respuesta)
        //                {
        //                    model.Clientes.Clear();

        //                    if (res.Clientes != null && res.Clientes.Any())
        //                    {
        //                        foreach (var item in res.Clientes)
        //                        {
        //                            Clientes uncliente = new Clientes
        //                            {
        //                                Nombre = item.Nombre ?? "Sin nombre",
        //                                Apellido1 = item.Apellido1 ?? "Sin primer apellido",
        //                                Apellido2 = item.Apellido2 ?? "Sin segundo apellido",
        //                                Usuario = item.Username ?? "Sin usuario",
        //                                Email = item.Email ?? "Sin email"
        //                            };
        //                            model.Clientes.Add(uncliente);
        //                        }

        //                        System.Diagnostics.Debug.WriteLine($"Se cargaron {model.Clientes.Count} clientes");
        //                    }
        //                    else
        //                    {
        //                        ViewBag.Mensaje = "No hay clientes disponibles";
        //                    }
        //                }
        //                else
        //                {
        //                    if (res?.errores != null && res.errores.Any())
        //                    {
        //                        ViewBag.Error = string.Join(", ", res.errores);
        //                    }
        //                    else
        //                    {
        //                        ViewBag.Error = "Error al obtener los clientes del servidor";
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                ViewBag.Error = ObtenerMensajeError(response.StatusCode);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ViewBag.Error = "Error al obtener clientes: " + ex.Message;
        //        System.Diagnostics.Debug.WriteLine($"Error en ObtenerClientesDesdeAPI: {ex.Message}");
        //    }

        //    return model;
        //}

    }
}
