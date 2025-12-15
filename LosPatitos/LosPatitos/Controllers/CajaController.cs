using Microsoft.AspNetCore.Mvc;
using LosPatitos.Models;
using LosPatitos.Service;
using System.Threading.Tasks;
using System.Text.Json;

namespace LosPatitos.Controllers
{
    public class CajaController : Controller
    {
        private readonly ICajaService _cajaService;
        private readonly ISinpeService _sinpeService;
        private readonly IBitacoraService _bitacora;
        public CajaController(ICajaService cajaService, ISinpeService sinpeService, IBitacoraService bitacora)
        {
            _cajaService = cajaService;
            _sinpeService = sinpeService;
            _bitacora = bitacora;
    
        }

        public async Task<IActionResult> Index(int idComercio)
        {
            var cajas = await _cajaService.ObtenerCajasComercioAsync(idComercio);
            ViewBag.IDComercio = idComercio;
            return View(cajas);
        }

        [HttpGet]
        public IActionResult Crear(int idComercio)
        {
            var caja = new Caja { IDComercio = idComercio };
            return View(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Crear(Caja model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError(string.Empty, "No todos los campos están siendo introducidos o hay datos vaciós");
                return View(model);
            }

            var resultado = await _cajaService.RegistrarCajaAsync(model);
            if(!resultado)
            {
                ModelState.AddModelError(string.Empty, "Perdón pero ya existe una caja para el nombre de este comercio");
                return View(model);
            }

            await _bitacora.RegistrarEventoAsync(new BitacoraEvento
            {
                TablaEvento = "Cajas",
                TipoEvento = "Registrar",
                DescripcionEvento = $"Se logró registrar la caja correctamente {model.Nombre}",
                DatosPosteriores = JsonSerializer.Serialize(model)
            });

            TempData["MensajeExito"] = $"La caja {model.Nombre} se registró correctamente.";
            return RedirectToAction("Index", new { idComercio = model.IDComercio });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var caja = await _cajaService.ObtenerIDAsync(id);
            if (caja == null)
            {
                return NotFound();
            }

            return View(caja);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Caja model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var resultado = await _cajaService.ActualizarCajaAsync(model);
            if (!resultado)
            {
                ModelState.AddModelError(string.Empty, "Ya existe una caja con este nombre no se debe de duplicar");
                return View(model);
            }

            return RedirectToAction("Index", new { idComercio = model.IDComercio });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var caja = await _cajaService.ObtenerIDAsync(id);
            if (caja == null)
            {
                TempData["Error"] = "La caja no fue encontrada";
                return RedirectToAction("Index", new { idComercio = 0 });
            }

            var datosAntes = JsonSerializer.Serialize(caja);
            var resultado = await _cajaService.EliminarCajaAsync(id);
            if(resultado)
            {
                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Cajas",
                    TipoEvento = "Eliminar",
                    DescripcionEvento = $"La caja fue eliminad: {caja.Nombre}",
                    DatosAnteriores = datosAntes
                });

                TempData["Exito"] = "La caja fue eliminada correctamente";
            }

            else
            {
                TempData["Error"] = "No fue posible eliminar la caja";
            }

            return RedirectToAction("Index", new { idComercio = caja.IDComercio });
        }
        

        public async Task<IActionResult> verSINPE(int id)
        {
            var sinpes = await _sinpeService.ObtenerCajaAsync(id);
            ViewBag.IDCaja = id;
            return View(sinpes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SincronizarSINPE(int idSinpe, int idCaja)
        {
            var resultado = await _sinpeService.SincronizarSinpeAsync(idSinpe);
            await _bitacora.RegistrarEventoAsync(new BitacoraEvento
            {
                TablaEvento = "Sinpes",
                TipoEvento = "Editar",
                DescripcionEvento = resultado
                    ? $"SINPE {idSinpe} fue sincronizado "
                    : $"Se dio un error al sincronizar el SINPE {idSinpe}"
            });
            return RedirectToAction("verSINPE", new { id = idCaja });
        }
    }
}
