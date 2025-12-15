using LosPatitos.Service;
using Microsoft.AspNetCore.Mvc;

namespace LosPatitos.Controllers
{
    public class ReportesController : Controller
    {
        private readonly IReporteMensualService _service;
        public ReportesController(IReporteMensualService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var reportes = await _service.ObtenerListadoAsync();
            return View(reportes);
        }
        [HttpPost]
        public async Task<IActionResult> GenerarReportes()
        {
            await _service.GenerarReportesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
