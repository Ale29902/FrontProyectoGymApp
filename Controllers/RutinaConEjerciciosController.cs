using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using FrontProyectoFit.Models;
using FrontProyectoFit.Models.modelos.request;
using ProyectoConc.Entidades.Request;
using ProyectoConc.Entidades.Response;
using Backappnutri.Entidades.Request;
using Backappnutri.Entidades.Response;
using Backappnutri.Entidades.Modelos;
using System.Reflection;
using Rutina_Ejercicios = FrontProyectoFit.Models.Rutina_Ejercicios;

namespace FrontProyectoFit.Controllers
{
    public class RutinaConEjerciciosController : BaseController
    {

        [HttpGet]
        public async Task<ActionResult> Index()
        {
            var sessionCheck = CheckSession2();
            if (sessionCheck != null)
                return sessionCheck;

            try
            {
                var model = new RutinaConEjerciciosModel();
                string nombreRutina = Session["RutinaNombre"]?.ToString();

                if (string.IsNullOrEmpty(nombreRutina))
                {
                    TempData["ErrorMessage"] = "No se especificó la rutina a visualizar";
                    return RedirectToAction("Index", "MenuPrincipal");
                }

                model.NombreRutina = nombreRutina;

                var ejercicios = await ObtenerEjerciciosRutinaDesdeAPI(model);
                model.Ejercicios = ejercicios?.Select(e => new Ejercicios
                {
                    Nombre = e.Nombre_Ejercicio,
                    Descripcion = e.Descripcion,
                    Categoria = e.Categoria,
                    MusculoObjetivo = e.MusculoObjetivo
                }).ToList() ?? new List<Ejercicios>();

                ViewBag.RutinaNombre = nombreRutina;
                ViewBag.ActiveSection = "rutina-ejercicios";

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar los datos de la rutina: " + ex.Message;
                return View(new RutinaConEjerciciosModel());
            }
        }

        [HttpPost]
        public async Task<JsonResult> ObtenerEjerciciosRutina()
        {
            var sessionCheck = CheckSession2();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var model = new RutinaConEjerciciosModel
                {
                    NombreRutina = Session["RutinaNombre"]?.ToString()
                };

                var ejercicios = await ObtenerEjerciciosRutinaDesdeAPI(model);
                return Json(new { success = true, data = ejercicios, message = "Ejercicios de rutina obtenidos correctamente" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al obtener ejercicios: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> ObtenerEjerciciosDisponibles()
        {
            var sessionCheck = CheckSession2();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var ejercicios = await ObtenerEjerciciosParaRutinaDesdeAPI();
                return Json(new { success = true, data = ejercicios, message = "Ejercicios disponibles obtenidos correctamente" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al obtener ejercicios disponibles: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // CORRECCIÓN PARA EL CONTROLLER - RutinaConEjerciciosController.cs

        [HttpPost]
        public async Task<JsonResult> CrearCategoria(RutinaConEjerciciosModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                Console.WriteLine($"📥 Controller recibió: Categoria='{model.Categoria}', Desc='{model.DescripcionCategoria}'");
                Console.WriteLine($"📥 Session: Rutina='{Session["RutinaNombre"]}', Usuario={Session["UsuarioID"]}");

                var request = new ReqCrearCategoria
                {
                    NombreRutina = Convert.ToString(Session["RutinaNombre"]),
                    ID_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    Categoria = model.Categoria,
                    DescripcionCategoria = model.DescripcionCategoria ?? ""
                };

                // QUITA ESTA LÍNEA QUE DA ERROR
                // Console.WriteLine($"📤 Enviando a API: {System.Text.Json.JsonSerializer.Serialize(request)}");

                Console.WriteLine($"📤 Enviando a API - Categoria: {request.Categoria}");

                var response = await CallApiAsync<ResCrearCategoria>("Menu/Ejercicios/Categoria", request);

                Console.WriteLine($"📥 Respuesta API: respuesta={response?.respuesta}, mensaje='{response?.mensaje}'");
                if (response?.errores?.Any() == true)
                {
                    Console.WriteLine($"📥 Errores: {string.Join(", ", response.errores.Select(e => e.Message))}");
                }

                if (response?.respuesta == true)
                {
                    return Json(new { success = true, message = response.mensaje ?? "Categoría creada exitosamente" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string errorMsg = "Error al crear categoría";
                    if (response?.errores?.Any() == true)
                    {
                        errorMsg = string.Join(", ", response.errores.Select(e => e.Message));
                    }
                    else if (!string.IsNullOrEmpty(response?.mensaje))
                    {
                        errorMsg = response.mensaje;
                    }
                    Console.WriteLine($"❌ Error: {errorMsg}");
                    return Json(new { success = false, error = errorMsg }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return Json(new { success = false, error = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> CrearSubcategoria(RutinaConEjerciciosModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                Console.WriteLine($"📥 CrearSubcategoria - Categoria: '{model.Categoria}', Subcategoria: '{model.Subcategoria}'");

                var request = new ReqCrearSubCategoria
                {
                    NombreRutina = Convert.ToString(Session["RutinaNombre"]),
                    ID_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    Categoria = model.Categoria,
                    SubCategoria = model.Subcategoria,
                    DescripcionCategoria = model.DescripcionCategoria ?? ""
                };

                var response = await CallApiAsync<ResCrearSubCategoria>("Menu/Ejercicios/SubCategoria", request);

                if (response?.respuesta == true)
                {
                    return Json(new { success = true, message = "Subcategoría creada exitosamente" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string errorMsg = "Error al crear subcategoría";
                    if (response?.errores?.Any() == true)
                    {
                        errorMsg = string.Join(", ", response.errores.Select(e => e.Message));
                    }
                    else if (!string.IsNullOrEmpty(response?.mensaje))
                    {
                        errorMsg = response.mensaje;
                    }

                    // CORRECCIÓN: Si hay error por ejercicios existentes, ofrecer alternativa
                    if (errorMsg.Contains("ejercicios") || errorMsg.Contains("existente"))
                    {
                        errorMsg += ". ¿Desea mover los ejercicios existentes a esta subcategoría?";
                        return Json(new
                        {
                            success = false,
                            error = errorMsg,
                            requiereConfirmacion = true,
                            categoria = model.Categoria,
                            subcategoria = model.Subcategoria
                        }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { success = false, error = errorMsg }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception en CrearSubcategoria: {ex.Message}");
                return Json(new { success = false, error = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public async Task<JsonResult> AgregarEjercicio(RutinaConEjerciciosModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                // Validar que al menos tenga ejercicio
                if (string.IsNullOrWhiteSpace(model.NombreEjercicio))
                {
                    return Json(new { success = false, error = "Debe proporcionar un ejercicio" }, JsonRequestBehavior.AllowGet);
                }

                // CORRECCIÓN: Convertir cadenas vacías a NULL
                var request = new ReqCrearEjercicio_Rutina
                {
                    NombreRutina = Convert.ToString(Session["RutinaNombre"]),
                    Nombre_Ejercicio = model.NombreEjercicio,
                    ID_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    Categoria = string.IsNullOrWhiteSpace(model.Categoria) ? null : model.Categoria,
                    subcategoria = string.IsNullOrWhiteSpace(model.Subcategoria) ? null : model.Subcategoria,
                    DescripcionCategoria = model.DescripcionCategoria ?? "",
                    ordenEnGrupo = model.OrdenEnGrupo,
                    Series = model.Series,
                    Repeticiones = model.Repeticiones,
                    Duracion = 1,
                    Descanso = model.Descanso,
                    peso = model.peso,
                    Notas = model.Notas ?? "",
                    NotasCliente = model.NotasCliente ?? ""
                };

                Console.WriteLine($"➕ Agregando ejercicio: '{request.Nombre_Ejercicio}'");
                Console.WriteLine($"   Categoria: '{request.Categoria}', Subcategoria: '{request.subcategoria}', Orden: {request.ordenEnGrupo}");

                var response = await CallApiAsync<ResCrearEjercicio_Rutina>("Menu/Ejercicios/Registrar", request);

                if (response?.respuesta == true)
                {
                    return Json(new { success = true, message = "Ejercicio agregado exitosamente a la rutina" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string errorMsg = "Error al agregar";
                    if (response?.errores?.Any() == true)
                    {
                        errorMsg = string.Join(", ", response.errores.Select(e => e.Message));
                    }
                    else if (!string.IsNullOrEmpty(response?.mensaje))
                    {
                        errorMsg = response.mensaje;
                    }
                    Console.WriteLine($"❌ Error al agregar: {errorMsg}");
                    return Json(new { success = false, error = errorMsg }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception en AgregarEjercicio: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return Json(new { success = false, error = "Error al agregar: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> EditarEjercicio(RutinaConEjerciciosModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                Console.WriteLine($"✏️ EditarEjercicio - Nombre: '{model.NombreEjercicio}', Cat: '{model.Categoria}', Orden: {model.OrdenEnGrupo}");

                string endpoint;
                object request;

                // Decidir qué SP usar basado en si tiene categoría ACTUAL
                bool tieneCategoria = !string.IsNullOrEmpty(model.Categoria);

                if (tieneCategoria)
                {
                    // Ejercicio CON categoría
                    endpoint = "Menu/Ejercicios/EditarConCategoria";
                    request = new ReqEditarEjercicio_Rutina
                    {
                        nombreRutina = Session["RutinaNombre"]?.ToString(),
                        nombreEjercicio = model.NombreEjercicio,
                        ID_usuario = Convert.ToInt64(Session["UsuarioID"]),
                        categoria = model.Categoria,
                        subcategoria = model.Subcategoria,
                        ordenActual = model.OrdenEnGrupo,
                        nuevaCategoria = model.nuevaCategoria,
                        nuevaSubcategoria = model.nuevaSubcategoria,
                        nuevoOrden = model.nuevoOrdenEnGrupo,
                        series = model.Series,
                        repeticiones = model.Repeticiones,
                        descanso = model.Descanso,
                        peso = model.peso,
                        notas = model.Notas
                    };
                    Console.WriteLine($"📤 Editando CON categoría");
                }
                else
                {
                    // Ejercicio SIN categoría
                    endpoint = "Menu/Ejercicios/EditarSinCategoria";
                    request = new ReqEditarEjercicio_Rutina
                    {
                        nombreRutina = Session["RutinaNombre"]?.ToString(),
                        nombreEjercicio = model.NombreEjercicio,
                        ID_usuario = Convert.ToInt64(Session["UsuarioID"]),
                        ordenActual = model.OrdenEnGrupo,
                        nuevoOrden = model.nuevoOrdenEnGrupo,
                        series = model.Series,
                        repeticiones = model.Repeticiones,
                        descanso = model.Descanso,
                        peso = model.peso,
                        notas = model.Notas
                    };
                    Console.WriteLine($"📤 Editando SIN categoría");
                }

                var response = await CallApiAsync<dynamic>(endpoint, request);

                Console.WriteLine($"📥 Respuesta API: {response?.respuesta}");

                if (response?.respuesta == true)
                {
                    return Json(new { success = true, message = "Ejercicio editado exitosamente" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string errorMsg = "Error al editar ejercicio";
                    if (response?.error != null && response.error.Count > 0)
                    {
                        errorMsg = response.error[0].Message;
                    }
                    Console.WriteLine($"❌ Error: {errorMsg}");
                    return Json(new { success = false, error = errorMsg }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                return Json(new { success = false, error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<JsonResult> EliminarEjercicio(string nombreEjercicio, string categoria, string subcategoria, int ordenEnGrupo)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                Console.WriteLine($"🔍 EliminarEjercicio - Nombre: '{nombreEjercicio}', Cat: '{categoria}', Subcat: '{subcategoria}', Orden: {ordenEnGrupo}");

                // Determinar si es categoría o ejercicio
                bool esCategoria = nombreEjercicio != null && nombreEjercicio.StartsWith("[CATEGORÍA:");
                bool tieneCategoria = !string.IsNullOrEmpty(categoria);

                string endpoint;
                object request;

                if (esCategoria)
                {
                    // Eliminar categoría completa
                    endpoint = "Menu/Ejercicios/EliminarCategoria";
                    request = new ReqEliminarCategoria
                    {
                        NombreRutina = Session["RutinaNombre"]?.ToString(),
                        ID_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                        Categoria = categoria,
                        Subcategoria = !string.IsNullOrEmpty(subcategoria) ? subcategoria : null
                    };
                    Console.WriteLine($"📤 Eliminando CATEGORÍA: {categoria}");
                }
                else if (tieneCategoria)
                {
                    // Ejercicio CON categoría
                    endpoint = "Menu/Ejercicios/EliminarConCategoria";
                    request = new ReqEliminarEjercicio_Rutina
                    {
                        nombrerutina = Session["RutinaNombre"]?.ToString(),
                        nombreEjercicio = nombreEjercicio,
                        ID_usuario = Convert.ToInt64(Session["UsuarioID"]),
                        categoria = categoria,
                        Subcategoria = !string.IsNullOrEmpty(subcategoria) ? subcategoria : null,
                        orden = ordenEnGrupo
                    };
                    Console.WriteLine($"📤 Eliminando ejercicio CON categoría: {nombreEjercicio}");
                }
                else
                {
                    // Ejercicio SIN categoría
                    endpoint = "Menu/Ejercicios/EliminarSinCategoria";
                    request = new ReqEliminarEjercicio_Rutina
                    {
                        nombrerutina = Session["RutinaNombre"]?.ToString(),
                        nombreEjercicio = nombreEjercicio,
                        ID_usuario = Convert.ToInt64(Session["UsuarioID"]),
                        orden = ordenEnGrupo
                    };
                    Console.WriteLine($"📤 Eliminando ejercicio SIN categoría: {nombreEjercicio}");
                }

                var response = await CallApiAsync<dynamic>(endpoint, request);

                Console.WriteLine($"📥 Respuesta API: {response?.respuesta}");

                if (response?.respuesta == true)
                {
                    return Json(new { success = true, message = "Eliminado exitosamente" }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    string errorMsg = "No se pudo eliminar";
                    if (response?.error != null && response.error.Count > 0)
                    {
                        errorMsg = response.error[0].Message;
                    }
                    Console.WriteLine($"❌ Error: {errorMsg}");
                    return Json(new { success = false, error = errorMsg }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Exception: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");
                return Json(new { success = false, error = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        [HttpPost]
        public async Task<JsonResult> ObtenerClientes()
        {
            var sessionCheck = CheckSession2();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var clientes = await ObtenerClientesDesdeAPI();
                return Json(new { success = true, data = clientes, message = "Clientes obtenidos correctamente" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al obtener clientes: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> AsignarRutinaCliente(string username, string notas)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            var rutinaNombre = Session["RutinaNombre"]?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(rutinaNombre))
            {
                return Json(new
                {
                    success = false,
                    error = "Usuario y rutina son requeridos"
                }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                var requestAsignar = new ReqAsignarRutina
                {
                    Username = username,
                    RutinaNombre = rutinaNombre,
                    Notas = notas ?? "",
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"])
                };

                var responseAsignar = await CallApiAsync<ResAsignarRutina>(
                    "Menu/Cliente/AsignarRutina",
                    requestAsignar
                );

                if (responseAsignar?.respuesta != true)
                {
                    var errorMsg = responseAsignar?.errores?.FirstOrDefault()?.Message ?? "Error desconocido";
                    return Json(new
                    {
                        success = false,
                        error = $"Error al asignar la rutina: {errorMsg}"
                    }, JsonRequestBehavior.AllowGet);
                }

                // El API ya manejó el envío del correo
                return Json(new
                {
                    success = true,
                    message = responseAsignar.mensaje ?? "Rutina asignada correctamente"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = $"Error inesperado: {ex.Message}"
                }, JsonRequestBehavior.AllowGet);
            }
        }

        private async Task<List<Rutina_Ejercicios>> ObtenerEjerciciosRutinaDesdeAPI(RutinaConEjerciciosModel model)
        {
            try
            {
                if (Session["UsuarioID"] == null || Session["RutinaNombre"] == null)
                {
                    return new List<Rutina_Ejercicios>();
                }

                var usuarioId = Convert.ToInt64(Session["UsuarioID"]);
                var request = new ReqObtenerEjercicos_Rutina
                {
                    Id_Usuario = usuarioId,
                    Nombre_Rutina = Convert.ToString(Session["RutinaNombre"])
                };

                var response = await CallApiAsync<ResObtenerRutina_Ejercicios>("Menu/Ejercicios/Mostrar", request);

                if (response?.respuesta == true && response.Ejercicios?.Any() == true)
                {
                    var ejercicios = response.Ejercicios.Select(ejercicio => new Rutina_Ejercicios
                    {
                        Nombre_Ejercicio = ejercicio.Nombre_Ejercicio ?? "Sin nombre",
                        Orden = ejercicio.Orden,
                        OrdenEnGrupo = ejercicio.OrdenEnGrupo,
                        Series = ejercicio.Series,
                        Repeticiones = ejercicio.Repeticiones,
                        Descanso = ejercicio.Descanso,
                        peso = ejercicio.peso,
                        Notas = ejercicio.Notas ?? "",
                        Descripcion = ejercicio.Descripcion ?? "",
                        VideoURL = ejercicio.VideoURL ?? "",
                        Categoria = ejercicio.Categoria ?? "",
                        Subcategoria = ejercicio.Subcategoria ?? "",
                        DescripcionCategoria = ejercicio.DescripcionCategoria ?? "",
                        MusculoObjetivo = ejercicio.MusculoObjetivo ?? "",
                        
                    })
                    .OrderBy(e => e.Categoria)
                    .ThenBy(e => e.Subcategoria)
                    .ThenBy(e => e.OrdenEnGrupo)
                    .ToList();

                    Console.WriteLine($"📊 Cargados {ejercicios.Count} registros de la rutina");
                    return ejercicios;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error obteniendo ejercicios de rutina: {ex.Message}");
            }

            return new List<Rutina_Ejercicios>();
        }
        private async Task<List<EjerciciosDisponible>> ObtenerEjerciciosParaRutinaDesdeAPI()
        {
            try
            {
                var request = new ReqObtenerEjercicios
                {
                    ID_usuario = Convert.ToInt64(Session["UsuarioID"])
                };

                var response = await CallApiAsync<ResObtenerEjercicios>("Menu/Ejercicio/Mostrar", request);

                if (response?.respuesta == true && response.Ejercicios?.Any() == true)
                {
                    var ejerciciosList = response.Ejercicios.Select(item => new EjerciciosDisponible
                    {
                        Nombre = item.Nombre ?? "Sin nombre",
                        Descripcion = item.Descripcion ?? "Sin descripción",
                        Categoria = item.Categoria ?? "Sin categoría",
                        MusculoObjetivo = item.MusculoObjetivo ?? "Sin grupo muscular",
                        VideoURL = item.VideoURL ?? ""
                    }).ToList();

                    return ejerciciosList;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo ejercicios disponibles: {ex.Message}");
            }

            return new List<EjerciciosDisponible>();
        }

        private async Task<List<Clientes>> ObtenerClientesDesdeAPI()
        {
            try
            {
                var request = new ReqObtenerClientes { ID_usuario = Convert.ToInt64(Session["UsuarioID"]) };
                var response = await CallApiAsync<ResObtenerClientes>("Menu/Cliente/Mostrar", request);

                if (response?.respuesta == true && response.Clientes?.Any() == true)
                {
                    return response.Clientes.Select(item => new Clientes
                    {
                        Nombre = item.Nombre ?? "Sin nombre",
                        Apellido1 = item.Apellido1 ?? "Sin primer apellido",
                        Apellido2 = item.Apellido2 ?? "Sin segundo apellido",
                        Usuario = item.Username ?? "Sin usuario",
                        Email = item.Email ?? "Sin email"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo clientes: {ex.Message}");
            }
            return new List<Clientes>();
        }

        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }

    }
}