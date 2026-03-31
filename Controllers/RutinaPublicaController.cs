using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using FrontProyectoFit.Models;
using Backappnutri.Entidades.Request;
using Backappnutri.Entidades.Response;
using System.Collections.Generic;

namespace FrontProyectoFit.Controllers
{
    public class RutinaPublicaController : BaseController
    {
        [HttpGet]
        public async Task<ActionResult> Ver(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Token de acceso requerido";
                return View("Error");
            }

            try
            {
                // Obtener rutina usando el token
                var request = new ReqObtenerRutinaAsignada
                {
                    Token = token
                };

                var response = await CallApiAsync<ResObtenerRutinaAsignada>("rutina/ver", request);

                if (response?.respuesta == true && response.datos != null)
                {
                    var model = new RutinaPublicaModel
                    {
                        Cliente = new ClientePublico
                        {
                            Nombre = response.datos.usuario.Nombre,
                            Apellido1 = response.datos.usuario.Apellido1,
                            Apellido2 = response.datos.usuario.Apellido2,
                            Username = response.datos.usuario.Username,
                            Email = response.datos.usuario.Email,

                            // Datos físicos
                            Peso = response.datos.usuario.Peso,
                            FechaNacimiento = response.datos.usuario.FechaNacimiento,
                            Estatura = response.datos.usuario.Estatura,
                            PorcentajeGrasa = response.datos.usuario.PorcentajeGrasa,

                            // Datos de entrenamiento
                            ObjetivosUsuario = response.datos.usuario.ObjetivosUsuario,
                            TipoEntrenamiento = response.datos.usuario.TipoEntrenamiento,
                            FechaAsignacion = response.datos.usuario.FechaAsignacion,
                            DuracionEjercicio = response.datos.usuario.DuracionEjercicio,
                            HistorialMedico = response.datos.usuario.HistorialMedico

                        },
                        Rutina = new RutinaCompleta
                        {
                            Nombre = response.datos.rutina.Nombre,
                            Descripcion = response.datos.rutina.Descripcion,
                            Nivel = response.datos.rutina.Nivel,
                            Objetivo = response.datos.rutina.Objetivo,
                            TotalEjercicios = response.datos.rutina.TotalEjercicios,
                            FechaInicioEntrenamiento = response.datos.rutina.FechaInicioEntrenamiento,
                            DuracionEntrenamiento = response.datos.rutina.DuracionEntrenamiento,
                            FechaCambioRutina = response.datos.rutina.FechaCambioRutina,
                            Ejercicios = response.datos.rutina.Ejercicios?
                                .Where(e =>
                                {
                                    // Filtrar solo ejercicios reales, no categorías/subcategorías
                                    var tipo = e.TipoElemento ?? "EJERCICIO";
                                    return tipo.Equals("EJERCICIO", StringComparison.OrdinalIgnoreCase);
                                })
                                .Select(e => new EjercicioPublico
                                {
                                    Nombre = LimpiarNombreEjercicio(e.Nombre_Ejercicio),
                                    Orden = e.Orden,
                                    TipoElemento = e.TipoElemento ?? "EJERCICIO",

                                    // ✅ Limpiar categorías y subcategorías
                                    CategoriaRutina = LimpiarTexto(e.CategoriaRutina),
                                    Subcategoria = LimpiarTexto(e.Subcategoria),
                                    DescripcionCategoria = e.DescripcionCategoria ?? string.Empty,

                                    // Parámetros del ejercicio
                                    Series = e.Series,
                                    Repeticiones = e.Repeticiones,
                                    Descanso = e.Descanso,
                                    Peso = e.Peso,
                                    Notas = e.Notas,

                                    // Info del ejercicio base
                                    VideoURL = e.VideoURL,
                                    Categoria = e.Categoria,
                                    MusculoObjetivo = e.MusculoObjetivo
                                })
                                .OrderBy(e => e.Orden)
                                .ToList()
                        },
                        Token = token
                    };

                    return View("Index", model);
                }
                else
                {
                    ViewBag.Error = "El enlace no es válido o ha expirado";
                    if (response?.errores?.Any() == true)
                    {
                        ViewBag.ErrorDetalle = string.Join(", ", response.errores.Select(e => e.Message));
                    }
                    return View("Error");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar la rutina: " + ex.Message;
                return View("Error");
            }
        }

        [HttpGet]
        public ActionResult Error()
        {
            return View();
        }

        // Método helper para limpiar textos no deseados
        private string LimpiarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return string.Empty;

            var textoLimpio = texto.Trim();

            // Lista de textos a considerar como vacíos
            var textosInvalidos = new[] {
                "sin subcategoría",
                "sin subcategoria",
                "sin categoría",
                "sin categoria",
                "n/a",
                "ninguno",
                "ninguna"
            };

            if (textosInvalidos.Any(t => textoLimpio.Equals(t, StringComparison.OrdinalIgnoreCase)))
                return string.Empty;

            return textoLimpio;
        }

        // Método para limpiar nombres de ejercicio
        private string LimpiarNombreEjercicio(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "Sin nombre";

            // Remover patrones como "[CATEGORÍA: ... ]" o similares
            var nombreLimpio = System.Text.RegularExpressions.Regex.Replace(
                nombre,
                @"\[.*?:.*?\]",
                "",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase
            ).Trim();

            // Si después de limpiar queda vacío, retornar el nombre original sin los corchetes
            if (string.IsNullOrWhiteSpace(nombreLimpio))
            {
                // Intentar extraer solo el contenido después de los dos puntos
                var match = System.Text.RegularExpressions.Regex.Match(
                    nombre,
                    @"\[.*?:\s*(.+?)\s*\]",
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase
                );

                if (match.Success && match.Groups.Count > 1)
                {
                    return match.Groups[1].Value.Trim();
                }

                return nombre; // Si todo falla, retornar el original
            }

            return nombreLimpio;
        }

    }

    // Modelos específicos para la vista pública
    
}