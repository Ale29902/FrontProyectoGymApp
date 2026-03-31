
using Backappnutri.Entidades.Request;
using Backappnutri.Entidades.Response;
using FrontProyectoFit.Models;
using FrontProyectoFit.Models.modelos.request;
using ProyectoConc.Entidades.Request;
using ProyectoConc.Entidades.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace FrontProyectoFit.Controllers
{
    public class MenuPrincipalController : BaseController
    {
        public async Task<ActionResult> Index()
        {
            var sessionCheck = CheckSession();
            Session["RutinaNombre"] = null;
            if (sessionCheck != null)

                return sessionCheck;

            try
            {
                var model = new MenuPrincipalModel
                {
                    Rutina = await ObtenerRutinasDesdeAPI(),
                    Ejercicios = await ObtenerEjerciciosDesdeAPI(),
                    Clientes = await ObtenerClientesDesdeAPI()
                };

                // Pasar la sección activa a la vista
                ViewBag.ActiveSection = GetActiveSection();

                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar los datos iniciales: " + ex.Message;
                ViewBag.ActiveSection = "rutinas";
                return View(new MenuPrincipalModel());
            }
        }

        [HttpPost]
        public ActionResult Logout()
        {
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }

        // ✅ AJAX endpoints usando BaseController completamente
        [HttpPost]
        public async Task<ActionResult> ObtenerRutinas()
        {
            Session["RutinaNombre"] = null;
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var rutinas = await ObtenerRutinasDesdeAPI();
                return Json(new { success = true, data = rutinas, message = "Rutinas obtenidas correctamente" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al obtener rutinas: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> ObtenerEjercicios()
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var ejercicios = await ObtenerEjerciciosDesdeAPI();
                return Json(new { success = true, data = ejercicios, message = "Ejercicios obtenidos correctamente" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al obtener ejercicios: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> ObtenerClientes()
        {
            var sessionCheck = CheckSession();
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

        private string GetActiveSection()
        {
            return TempData["ActiveSection"]?.ToString() ?? "rutinas";
        }

        private void SetActiveSection(string section)
        {
            TempData["ActiveSection"] = section;
        }

        // ================================
        // MÉTODOS PARA RUTINAS (MODIFICADOS)
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CrearRutina(MenuPrincipalModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            if (!ModelState.IsValid)
            {
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("rutinas");
                return View("Index", model);
            }

            try
            {
                var request = new ReqCrearRutina
                {
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    nombre = model.Nombre,
                    descripcion = model.Descripcion,
                    objetivo = model.Objetivo,
                    nivel = model.Nivel ?? "Intermedio", // Valor por defecto
                    duracionentrenamiento = model.DuracionEntrenamiento ?? 60,
                    fecha_inicio = model.FechaInicio ?? DateTime.Now,
                    fecha_cambiorutina = model.FechaCambioRutina
                };

                var response = await CallApiAsync<ResCrearRutina>("Menu/Rutina/Crear", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Rutina creada exitosamente";
                    SetActiveSection("rutinas");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo crear la rutina. Verifique los datos ingresados.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
            }

            model.Rutina = await ObtenerRutinasDesdeAPI();
            model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
            model.Clientes = await ObtenerClientesDesdeAPI();
            SetActiveSection("rutinas");
            return View("Index", model);
        }
        // ✅ Métodos privados usando SOLO BaseController.CallApiAsync
        private async Task<List<Rutinas>> ObtenerRutinasDesdeAPI()
        {
            try
            {
                var request = new ReqObtenerRutinas { ID_usuario = Convert.ToInt64(Session["UsuarioID"]) };
                var response = await CallApiAsync<ResObtenerRutinas>("Menu/Rutina/Mostrar", request);

                if (response?.respuesta == true && response.Rutinas?.Any() == true)
                {
                    return response.Rutinas.Select(item => new Rutinas
                    {
                        Nombre = item.Nombre ?? "Sin nombre",
                        Descripcion = item.Descripcion ?? "Sin descripción",
                        Objetivo = item.Objetivo ?? "Sin objetivo",
                        Nivel = item.Nivel ?? "Intermedio",
                        DuracionEntrenamiento = item.duracionentrenamiento,
                        FechaInicio = item.fechainicio,
                        FechaCambioRutina = item.fechacambiorutina
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo rutinas: {ex.Message}");
            }

            return new List<Rutinas>();
        }

        private async Task<List<Ejercicios>> ObtenerEjerciciosDesdeAPI()
        {
            try
            {
                var request = new ReqObtenerEjercicios { ID_usuario = Convert.ToInt64(Session["UsuarioID"]) };
                var response = await CallApiAsync<ResObtenerEjercicios>("Menu/Ejercicio/Mostrar", request);

                if (response?.respuesta == true && response.Ejercicios?.Any() == true)
                {
                    return response.Ejercicios.Select(item => new Ejercicios
                    {
                        Nombre = item.Nombre ?? "Sin nombre",
                        Descripcion = item.Descripcion ?? "Sin descripción",
                        Categoria = item.Categoria ?? "Sin categoría",
                        MusculoObjetivo = item.MusculoObjetivo ?? "Sin grupo muscular",
                        VideoURL = item.VideoURL ?? "Sin Video"
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo ejercicios: {ex.Message}");
            }

            return new List<Ejercicios>();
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
                        Apellido2 = item.Apellido2 ?? "",
                        Usuario = item.Username ?? "Sin usuario",
                        Email = item.Email ?? "Sin email",

                        // ✅ CORRECCIÓN: Asegurar que valores nulos se manejen correctamente
                        Peso = item.Peso,  // Mantener null si es null
                        Estatura = item.Estatura,  // Mantener null si es null
                        PorcentajeGrasa = item.PorcentajeGrasa,  // Mantener null si es null
                        FechaNacimiento = item.FechaNacimiento,

                        // ✅ CORRECCIÓN: Manejar strings vacíos vs null
                        Objetivo = string.IsNullOrWhiteSpace(item.Objetivo) ? "" : item.Objetivo,
                        TipoEntrenamiento = string.IsNullOrWhiteSpace(item.TipoEntrenamiento) ? "" : item.TipoEntrenamiento,
                        HistorialMedico = string.IsNullOrWhiteSpace(item.HistorialMedico) ? "" : item.HistorialMedico
                    }).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error obteniendo clientes: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack Trace: {ex.StackTrace}");
            }

            return new List<Clientes>();
        }
        // ✅ OPCIONAL: Método para cargar datos combinados vía AJAX
        [HttpPost]
        public async Task<ActionResult> CargarDatosIniciales()
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return ApiJsonResult(false, error: "Sesión expirada");

            try
            {
                var datos = new
                {
                    rutinas = await ObtenerRutinasDesdeAPI(),
                    ejercicios = await ObtenerEjerciciosDesdeAPI(),
                    clientes = await ObtenerClientesDesdeAPI()
                };

                return ApiJsonResult(true, data: datos, message: "Datos cargados correctamente");
            }
            catch (Exception ex)
            {
                return ApiJsonResult(false, error: "Error al cargar datos: " + ex.Message);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CrearEjercicio(MenuPrincipalModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            // Validación específica para ejercicios
            if (string.IsNullOrEmpty(model.Nombre) || string.IsNullOrEmpty(model.Descripcion) ||
                string.IsNullOrEmpty(model.Categoria) || string.IsNullOrEmpty(model.MusculoObjetivo))
            {
                if (string.IsNullOrEmpty(model.Nombre))
                    ModelState.AddModelError("Nombre", "El nombre del ejercicio es obligatorio");
                if (string.IsNullOrEmpty(model.Descripcion))
                    ModelState.AddModelError("Descripcion", "La descripción es obligatoria");
                if (string.IsNullOrEmpty(model.Categoria))
                    ModelState.AddModelError("Categoria", "La categoría es obligatoria");
                if (string.IsNullOrEmpty(model.MusculoObjetivo))
                    ModelState.AddModelError("MusculoObjetivo", "El músculo objetivo es obligatorio");
            }

            if (!string.IsNullOrEmpty(model.VideoURL) && !Uri.IsWellFormedUriString(model.VideoURL, UriKind.Absolute))
            {
                ModelState.AddModelError("VideoURL", "La URL del video no es válida");
            }

            if (!ModelState.IsValid)
            {
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("ejercicios");
                return View("Index", model);
            }

            try
            {
                var request = new ReqCrearEjercicio
                {
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    Nombre = model.Nombre,
                    Descripcion = model.Descripcion,
                    Categoria = model.Categoria,
                    MusculoObjetivo = model.MusculoObjetivo,
                    VideoURL = model.VideoURL ?? ""
                };

                var response = await CallApiAsync<ResCrearEjercicio>("Menu/Ejercicio/Crear", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Ejercicio creado exitosamente";
                    SetActiveSection("ejercicios");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo crear el ejercicio. Verifique los datos ingresados.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
            }

            model.Rutina = await ObtenerRutinasDesdeAPI();
            model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
            model.Clientes = await ObtenerClientesDesdeAPI();
            SetActiveSection("ejercicios");
            return View("Index", model);
        }



        // ================================
        // MÉTODO CREAR CLIENTE (ACTUALIZADO)
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CrearCliente(MenuPrincipalModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            // Limpiar errores de validación para campos opcionales
            var camposOpcionales = new[] { "Peso", "Estatura", "PorcentajeGrasa", "FechaNacimiento", "Objetivo", "TipoEntrenamiento", "HistorialMedico" };
            foreach (var campo in camposOpcionales)
            {
                if (ModelState.ContainsKey(campo))
                {
                    ModelState[campo].Errors.Clear();
                }
            }

            // Validación de campos obligatorios
            if (string.IsNullOrEmpty(model.Nombre))
                ModelState.AddModelError("Nombre", "El nombre es obligatorio");
            if (string.IsNullOrEmpty(model.Apellido1))
                ModelState.AddModelError("Apellido1", "El primer apellido es obligatorio");
            if (string.IsNullOrEmpty(model.Usuario))
                ModelState.AddModelError("Usuario", "El usuario es obligatorio");
            if (string.IsNullOrEmpty(model.Email))
                ModelState.AddModelError("Email", "El email es obligatorio");

            // Validaciones condicionales para campos numéricos SI tienen valor
            if (model.Peso.HasValue && model.Peso.Value <= 0)
                ModelState.AddModelError("Peso", "El peso debe ser mayor a 0");

            if (model.Estatura.HasValue && model.Estatura.Value <= 0)
                ModelState.AddModelError("Estatura", "La estatura debe ser mayor a 0");

            if (model.PorcentajeGrasa.HasValue && (model.PorcentajeGrasa.Value < 0 || model.PorcentajeGrasa.Value > 100))
                ModelState.AddModelError("PorcentajeGrasa", "El porcentaje de grasa debe estar entre 0 y 100");

            if (model.FechaNacimiento.HasValue && model.FechaNacimiento.Value > DateTime.Now)
                ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser futura");

            if (!ModelState.IsValid)
            {
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("clientes");
                return View("Index", model);
            }

            try
            {
                var request = new ReqCrearCliente
                {
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    nombre = model.Nombre,
                    apellido1 = model.Apellido1,
                    apellido2 = model.Apellido2 ?? "",
                    username = model.Usuario,
                    email = model.Email,
                    Peso = model.Peso,
                    Fecha_nacimiento = model.FechaNacimiento,
                    Estatura = model.Estatura,
                    PorcentajeGrasa = model.PorcentajeGrasa,
                    HistorialMedico = model.HistorialMedico,
                    Objetivo = model.Objetivo,
                    TipoEntrenamiento = model.TipoEntrenamiento
                };

                var response = await CallApiAsync<ResCrearCliente>("Menu/Cliente/Registrar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Cliente registrado exitosamente";
                    SetActiveSection("clientes");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo registrar el cliente. Verifique los datos ingresados.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
            }

            model.Rutina = await ObtenerRutinasDesdeAPI();
            model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
            model.Clientes = await ObtenerClientesDesdeAPI();
            SetActiveSection("clientes");
            return View("Index", model);
        }// ================================
        // MÉTODO AUXILIAR PARA VALIDAR EMAIL
        // ================================
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
        // ================================
        // MÉTODOS PARA RUTINAS (Eliminar/Editar)
        // ================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditarRutina(MenuPrincipalModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            if (string.IsNullOrEmpty(model.Nombre) || string.IsNullOrEmpty(model.NombreOriginal))
            {
                ModelState.AddModelError("", "El nombre original y nuevo son obligatorios para editar");
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("rutinas");
                return View("Index", model);
            }

            try
            {
                var request = new ReqEditarRutina
                {
                    Nombre = model.NombreOriginal,
                    ID_usuario = Convert.ToInt64(Session["UsuarioID"]),
                    nombre2 = model.Nombre,
                    Descripcion = model.Descripcion,
                    Objetivo = model.Objetivo,
                    Nivel = model.Nivel,
                    Duracion = 0, // No se usa
                    fecha_inicio = model.FechaInicio,
                    duracionentrenamiento = model.DuracionEntrenamiento,
                    fecha_cambiorutina = model.FechaCambioRutina
                };

                var response = await CallApiAsync<ResEditarRutina>("Menu/Rutina/Editar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Rutina editada exitosamente";
                    SetActiveSection("rutinas");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo editar la rutina. Verifique los datos ingresados.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
            }

            model.Rutina = await ObtenerRutinasDesdeAPI();
            model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
            model.Clientes = await ObtenerClientesDesdeAPI();
            SetActiveSection("rutinas");
            return View("Index", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EliminarRutina(string Nombre)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            if (string.IsNullOrEmpty(Nombre))
            {
                TempData["ErrorMessage"] = "El nombre de la rutina es obligatorio";
                SetActiveSection("rutinas");
                return RedirectToAction("Index");
            }

            try
            {
                var request = new ReqEliminarRutina
                {
                    Nombre = Nombre,
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"])
                };

                var response = await CallApiAsync<ResEliminarRutina>("Menu/Rutina/Eliminar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Rutina eliminada exitosamente";
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo eliminar la rutina";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            SetActiveSection("rutinas");
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditarEjercicio(MenuPrincipalModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            if (string.IsNullOrEmpty(model.Nombre) || string.IsNullOrEmpty(model.NombreOriginal))
            {
                ModelState.AddModelError("", "El nombre original y nuevo son obligatorios para editar");
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("ejercicios");
                return View("Index", model);
            }

            try
            {
                var request = new ReqEditarEjercicio
                {
                    Nombre = model.NombreOriginal,
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    nombre2 = model.Nombre,
                    Descripcion = model.Descripcion,
                    Categoria = model.Categoria,
                    MusculoObjetivo = model.MusculoObjetivo,
                    VideoURL = model.VideoURL ?? ""
                };

                var response = await CallApiAsync<ResEditarEjercicio>("Menu/Ejercicio/Editar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Ejercicio editado exitosamente";
                    SetActiveSection("ejercicios");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo editar el ejercicio. Verifique los datos ingresados.");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
            }

            model.Rutina = await ObtenerRutinasDesdeAPI();
            model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
            model.Clientes = await ObtenerClientesDesdeAPI();
            SetActiveSection("ejercicios");
            return View("Index", model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EliminarEjercicio(string Nombre)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            if (string.IsNullOrEmpty(Nombre))
            {
                TempData["ErrorMessage"] = "El nombre del ejercicio es obligatorio";
                SetActiveSection("ejercicios");
                return RedirectToAction("Index");
            }

            try
            {
                var request = new ReqEliminarEjercicios
                {
                    Nombre = Nombre,
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"])
                };

                var response = await CallApiAsync<ResEliminarEjercicio>("Menu/Ejercicio/Eliminar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Ejercicio eliminado exitosamente";
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo eliminar el ejercicio";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            SetActiveSection("ejercicios");
            return RedirectToAction("Index");
        }


        // ================================
        // MÉTODOS PARA CLIENTES (Eliminar/Editar)
        // ================================
        // Método EditarCliente - Mejorar validación de fecha
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditarCliente(MenuPrincipalModel model)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

      

            // Limpiar errores de validación para campos opcionales
            var camposOpcionales = new[] { "Peso", "Estatura", "PorcentajeGrasa", "FechaNacimiento",
                                    "Objetivo", "TipoEntrenamiento", "HistorialMedico" };
            foreach (var campo in camposOpcionales)
            {
                if (ModelState.ContainsKey(campo))
                {
                    ModelState[campo].Errors.Clear();
                }
            }

            if (string.IsNullOrEmpty(model.Usuario) || string.IsNullOrEmpty(model.UsuarioOriginal))
            {
                ModelState.AddModelError("", "El usuario original y nuevo son obligatorios para editar");
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("clientes");
                return View("Index", model);
            }

            // Validaciones condicionales SOLO SI tienen valor
            if (model.Peso.HasValue && model.Peso.Value <= 0)
                ModelState.AddModelError("Peso", "El peso debe ser mayor a 0");

            if (model.Estatura.HasValue && model.Estatura.Value <= 0)
                ModelState.AddModelError("Estatura", "La estatura debe ser mayor a 0");

            if (model.PorcentajeGrasa.HasValue && (model.PorcentajeGrasa.Value < 0 || model.PorcentajeGrasa.Value > 100))
                ModelState.AddModelError("PorcentajeGrasa", "El porcentaje de grasa debe estar entre 0 y 100");

            if (model.FechaNacimiento.HasValue && model.FechaNacimiento.Value.Date > DateTime.Now.Date)
                ModelState.AddModelError("FechaNacimiento", "La fecha de nacimiento no puede ser futura");

            if (!ModelState.IsValid)
            {
                model.Rutina = await ObtenerRutinasDesdeAPI();
                model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
                model.Clientes = await ObtenerClientesDesdeAPI();
                SetActiveSection("clientes");
                return View("Index", model);
            }

            try
            {
                var request = new ReqEditarCliente
                {
                    username = model.UsuarioOriginal,
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"]),
                    username2 = model.Usuario,
                    nombre = model.Nombre,
                    apellido1 = model.Apellido1,
                    apellido2 = model.Apellido2 ?? "",
                    email = model.Email,
                    activo = "Activo",
                    peso = model.Peso,  // Puede ser null
                    Estatura = model.Estatura,  // Puede ser null
                    PorcentajeGrasa = model.PorcentajeGrasa,  // Puede ser null
                    Fecha_nacimiento = model.FechaNacimiento,
                    Objetivo = model.Objetivo ?? "",
                    TipoEntrenamiento = model.TipoEntrenamiento ?? "",
                    HistorialMedico = model.HistorialMedico ?? ""
                };

                var response = await CallApiAsync<ResEditarCliente>("Menu/Cliente/Editar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Cliente editado exitosamente";
                    SetActiveSection("clientes");
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "No se pudo editar el cliente. Verifique los datos ingresados.");
                    System.Diagnostics.Debug.WriteLine($"Error API: {response?.errores}");
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error inesperado: " + ex.Message);
                System.Diagnostics.Debug.WriteLine($"Excepción: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack: {ex.StackTrace}");
            }

            model.Rutina = await ObtenerRutinasDesdeAPI();
            model.Ejercicios = await ObtenerEjerciciosDesdeAPI();
            model.Clientes = await ObtenerClientesDesdeAPI();
            SetActiveSection("clientes");
            return View("Index", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EliminarCliente(string username)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return sessionCheck;

            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "El username es obligatorio";
                SetActiveSection("clientes");
                return RedirectToAction("Index");
            }

            try
            {
                var request = new ReqEliminarCliente
                {
                    username = username,
                    Id_Usuario = Convert.ToInt64(Session["UsuarioID"])
                };

                var response = await CallApiAsync<ResEliminarCliente>("Menu/Cliente/Eliminar", request);

                if (response?.respuesta == true)
                {
                    TempData["SuccessMessage"] = "Cliente eliminado exitosamente";
                }
                else
                {
                    TempData["ErrorMessage"] = "No se pudo eliminar el cliente";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error: " + ex.Message;
            }

            SetActiveSection("clientes");
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult VerDetallesRutina(string nombre)
        {
            if (string.IsNullOrEmpty(nombre))
            {
                TempData["ErrorMessage"] = "Nombre de rutina no válido";
                return RedirectToAction("Index");
            }

            // Guardar el nombre de la rutina en TempData para pasar al otro controlador
            Session["RutinaNombre"] = nombre;
      


            // Redirigir al controlador RutinaEjercicios
            return RedirectToAction("Index", "RutinaConEjercicios");
        }

        // ================================
        // MÉTODOS DE BÚSQUEDA/FILTRADO
        // ================================

        [HttpPost]
        public async Task<ActionResult> BuscarRutinas(string searchTerm)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var todasLasRutinas = await ObtenerRutinasDesdeAPI();

                List<Rutinas> rutinasFiltradas;

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    rutinasFiltradas = todasLasRutinas;
                }
                else
                {
                    var termino = searchTerm.ToLower().Trim();
                    rutinasFiltradas = todasLasRutinas.Where(r =>
                        r.Nombre.ToLower().Contains(termino) ||
                        r.Descripcion.ToLower().Contains(termino) ||
                        r.Objetivo.ToLower().Contains(termino)
                    ).ToList();
                }

                return Json(new
                {
                    success = true,
                    data = rutinasFiltradas,
                    message = $"Se encontraron {rutinasFiltradas.Count} rutinas"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al buscar rutinas: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> BuscarEjercicios(string searchTerm)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var todosLosEjercicios = await ObtenerEjerciciosDesdeAPI();

                List<Ejercicios> ejerciciosFiltrados;

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    ejerciciosFiltrados = todosLosEjercicios;
                }
                else
                {
                    var termino = searchTerm.ToLower().Trim();
                    ejerciciosFiltrados = todosLosEjercicios.Where(e =>
                        e.Nombre.ToLower().Contains(termino) ||
                        e.Descripcion.ToLower().Contains(termino) ||
                        e.Categoria.ToLower().Contains(termino) ||
                        e.MusculoObjetivo.ToLower().Contains(termino)
                    ).ToList();
                }

                return Json(new
                {
                    success = true,
                    data = ejerciciosFiltrados,
                    message = $"Se encontraron {ejerciciosFiltrados.Count} ejercicios"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al buscar ejercicios: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public async Task<ActionResult> BuscarClientes(string searchTerm)
        {
            var sessionCheck = CheckSession();
            if (sessionCheck != null)
                return Json(new { success = false, error = "Sesión expirada" }, JsonRequestBehavior.AllowGet);

            try
            {
                var todosLosClientes = await ObtenerClientesDesdeAPI();

                List<Clientes> clientesFiltrados;

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    clientesFiltrados = todosLosClientes;
                }
                else
                {
                    var termino = searchTerm.ToLower().Trim();
                    clientesFiltrados = todosLosClientes.Where(c =>
                        c.Nombre.ToLower().Contains(termino) ||
                        c.Apellido1.ToLower().Contains(termino) ||
                        (c.Apellido2?.ToLower().Contains(termino) ?? false) ||
                        c.Usuario.ToLower().Contains(termino) ||
                        c.Email.ToLower().Contains(termino)
                    ).ToList();
                }

                return Json(new
                {
                    success = true,
                    data = clientesFiltrados,
                    message = $"Se encontraron {clientesFiltrados.Count} clientes"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = "Error al buscar clientes: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }


    }
}