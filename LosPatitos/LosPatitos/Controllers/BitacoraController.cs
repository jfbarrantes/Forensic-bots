using Microsoft.AspNetCore.Mvc;
using LosPatitos.Service;
using System.Threading.Tasks;

namespace LosPatitos.Controllers
{
    public class BitacoraController : Controller
    {
        private readonly IBitacoraService _bitacora;

        public BitacoraController(IBitacoraService bitacoraService)
        {
            _bitacora = bitacoraService;
        }

        public async Task<IActionResult> Index()
        {
            var eventos = await _bitacora.ObtenerEventosAsync();
            return View(eventos);
        }
    }
}
