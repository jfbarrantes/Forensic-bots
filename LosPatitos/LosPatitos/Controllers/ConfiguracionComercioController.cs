using Microsoft.AspNetCore.Mvc;
using LosPatitos.Service;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection.Metadata.Ecma335;
using LosPatitos.Models;

namespace LosPatitos.Controllers
{
    public class ConfiguracionComercioController : Controller
    {
        private readonly IConfiguracionComercioService _service;
        private readonly IComercioService _comercioService;

        public ConfiguracionComercioController(IConfiguracionComercioService service, IComercioService comercioService)
        {
            _service = service;
            _comercioService = comercioService;
        }

        public async Task<IActionResult> Index()
        {
            var listado = await _service.ObtenerListadoAsync();
            return View(listado);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            ViewBag.Comercios = new SelectList(
                await _comercioService.ObtenerTodoAsync(),
                "IDComercio",
                "Nombre"
            );

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ConfiguracionComercioCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var registrado = await _service.RegistrarAsync(model);

            if(!registrado)
            {
                ModelState.AddModelError(string.Empty, "Este comercio ya poseía una configuración que fue registrada");
                return RedirectToAction(nameof(Crear));
            }

            TempData["Exito"] = "La configuración fue registrada correctamente";
            return RedirectToAction("Index");

           
        }
    }
}
