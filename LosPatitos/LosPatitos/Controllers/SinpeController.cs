using LosPatitos.Service;
using Microsoft.AspNetCore.Mvc;
using LosPatitos.Models;
using System.Threading.Tasks;
using System;

namespace LosPatitos.Controllers
{
    public class SinpeController : Controller
    {
        private readonly ISinpeService _sinpeService;
        private readonly IBitacoraService _bitacora;

        public SinpeController(ISinpeService sinpeService, IBitacoraService bitacora)
        {
            _sinpeService = sinpeService;
            _bitacora = bitacora;
        }

        [HttpGet]
        public IActionResult Registrar(int idComercio)
        {
            var pago = new Sinpe
            {
                IDComercio = idComercio
            };
            return View(pago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(Sinpe model)
        {
            if(!ModelState.IsValid)
            {
                var errores = string.Join("; ", ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage));

                TempData["Error"] = $"Por favor corrija los campos: {errores}";
                return View(model);
            }

            try
            {
                var resultado = await _sinpeService.RegistrarPagoAsync(model);

                if(!resultado)
                {
                    TempData["Error"] = "no se logró encontrar una caja activa con este teléfono de destino";
                    return View(model);
                }

                await _bitacora.RegistrarEventoAsync(new BitacoraEvento
                {
                    TablaEvento = "Pagos SINPE",
                    TipoEvento = "Registrar",
                    DescripcionEvento = $"Si se registró un pago con valor de {model.Monto} a la caja {model.IDCaja}",
                    DatosPosteriores = System.Text.Json.JsonSerializer.Serialize(model),
                    FechaEvento = DateTime.Now,
                });

                TempData["Mensaje"] = $"El pago de valor {model.Monto} se logró registrar correctamente";
                return RedirectToAction("Registrar", new { idComercio = model.IDComercio });
            } catch (Exception ex)
            {
                TempData["Error"] = $"Se dio un error al registrar el pago: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> verSINPE(int idCaja)
        {
            var pagos = await _sinpeService.ObtenerCajaAsync(idCaja);
            ViewBag.IDCaja = idCaja;
            return View(pagos);
        }
    }
}
