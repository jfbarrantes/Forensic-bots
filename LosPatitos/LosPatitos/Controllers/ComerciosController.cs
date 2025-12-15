using LosPatitos.Models;
using LosPatitos.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace LosPatitos.Controllers
{
    public class ComerciosController : Controller
    {
        private readonly IComercioService _comercio;
        private readonly IBitacoraService _bitacora;

        public ComerciosController(IComercioService comercioService,IBitacoraService bitacoraService)
        {
            _comercio = comercioService;
            _bitacora = bitacoraService;
        }

        public async Task<IActionResult> Index()
        {
            var comercios = await _comercio.ObtenerTodoAsync();
            return View(comercios);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Comercio model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var resultado = await _comercio.RegistrarComercioAsync(model);

                if (!resultado)
                {
                    ModelState.AddModelError(string.Empty, "Ya existe un comercio que fue registrado");
                    return View(model);
                }

                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Comercios",
                    TipoEvento = "Registrar",
                    DescripcionEvento = "Se registró un nuevo comercio correctamente",
                    DatosPosteriores = System.Text.Json.JsonSerializer.Serialize(model)
                });

                return RedirectToAction(nameof(Index));
            } catch (Exception ex)
            {
                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Comercios",
                    TipoEvento = "Error",
                    DescripcionEvento = ex.Message,
                    StackTrace = ex.StackTrace
                });

                ModelState.AddModelError(string.Empty, "Se dio un error inesperado");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var comercio = await _comercio.ObtenerIDAsync(id);
            if (comercio == null)
            {
                return NotFound();
            }

            return View(comercio);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(ComercioEditViewModel model)
        {
            if(!ModelState.IsValid)
            {
                Console.WriteLine("El modelo usado es inválido para intentar editar el comercio");
                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        Console.WriteLine($"{entry.Key}: {error.ErrorMessage}");
                    }
                }
                return View(model);
            }
            try
            {
                var datosAntiguos = await _comercio.ObtenerIDAsync(model.IDComercio);

                if (datosAntiguos == null)
                {
                    Console.WriteLine($"No es posible encontrar un comercio con el ID {model.IDComercio}");
                    ModelState.AddModelError(string.Empty, "No se logró encontrar un comercio que se desea editar ");
                    return View(model);
                }
                var resultado = await _comercio.ActualizarComercioAsync(model);

                if (!resultado)
                {
                    Console.WriteLine($"No se logró actualizar ningún comercio con el ID {model.IDComercio}");
                    ModelState.AddModelError(string.Empty, "Se dio un error al actualizar la información del comercio");
                    return View(model);
                }

                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Comercios",
                    TipoEvento = "Editar",
                    DescripcionEvento = "Se editó el comercio correctamente",
                    DatosAnteriores = System.Text.Json.JsonSerializer.Serialize(datosAntiguos),
                    DatosPosteriores = System.Text.Json.JsonSerializer.Serialize(model),
                    FechaEvento = DateTime.Now
                });
                Console.WriteLine($"El comercio '{model.Nombre}' fue editado correctamente");
                return RedirectToAction(nameof(Index));
            } catch(Exception ex)
            {

                Console.WriteLine("Se encontró un error al editar comercio");
                Console.WriteLine($"Mensaje del error: {ex.Message}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"InnerException: {ex.InnerException.Message}");
                }

                Console.WriteLine(ex.StackTrace);

                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Comercios",
                    TipoEvento = "Error",
                    DescripcionEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    FechaEvento = DateTime.Now
                });

                ModelState.AddModelError(string.Empty, "Se dio un error inesperado");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var comercio = await _comercio.ObtenerDetallesAsync(id);
            if (comercio == null)
            {
                return NotFound();
            }

            return View(comercio);
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            var comercio = await _comercio.ObtenerIDAsync(id);
            if (comercio == null)
            {
                return NotFound();
            }

            return View(comercio);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmador(int id)
        {
            try
            {
                var comercio = await _comercio.ObtenerIDAsync(id);
                if (comercio == null)
                {
                    return NotFound();
                }

                comercio.Estado = false;
                comercio.Modificacion = DateTime.Now;
                
                await _comercio.ActualizarComercioAsync(new ComercioEditViewModel
                {
                    IDComercio = comercio.IDComercio,
                    Nombre = comercio.Nombre,
                    Identificacion = comercio.Identificacion,
                    Correo = comercio.Correo,
                    Telefono = comercio.Telefono,
                    Direccion = comercio.Direccion,
                    Estado = comercio.Estado,
                    Modificacion = comercio.Modificacion,
                });

                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Comercios",
                    TipoEvento = "Eliminar",
                    DescripcionEvento = "El comercio fue eliminado correctamente",
                    DatosAnteriores = System.Text.Json.JsonSerializer.Serialize(comercio)
                });

                TempData["MensajeExito"] = $"El comercio '{comercio.Nombre}' ha sido eliminado completamente";

                return RedirectToAction(nameof(Index));
               
            } catch (Exception ex)
            {
                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Comercios",
                    TipoEvento = "Error",
                    DescripcionEvento = ex.Message,
                    StackTrace = ex.StackTrace
                });

                TempData["Error"] = "Se dio un error al intentar eliminar el comercio";
                return BadRequest("Se dio un error al intentar eliminar el comercio");
            }
        }
    }
}
