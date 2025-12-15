using LosPatitos.Models;
using LosPatitos.Service;
using Microsoft.AspNetCore.Mvc;

namespace LosPatitos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SinpeApiController : Controller
    {
        private readonly ISinpeService _sinpeService;
        private readonly IConfiguracionComercioService _configService;
        private readonly ICajaService _cajaService;

        public SinpeApiController(ISinpeService sinpeService, IConfiguracionComercioService configService, ICajaService cajaService)
        {
            _sinpeService = sinpeService;
            _configService = configService;
            _cajaService = cajaService;
        }

        [HttpGet("consultar")]
        public async Task<IActionResult> ConsultarSinpes([FromQuery] string telefono)
        {
            var caja = await _cajaService.ObtenerTelefonoAsync(telefono);
            if (caja == null)
            {
                return NotFound(new { mensaje = "La caja no fue encontrada" });
            }

            var sinpes = await _sinpeService.ObtenerCajaAsync(caja.IDCaja.Value);
            var dto = sinpes.Select(s => new SinpeDto
            {
                IDSinpe = s.ID,
                TelefonoOrigen = s.TelefonoOrigen,
                NombreOrigen = s.NombreOrigen,
                TelefonoDestinatario = s.TelefonoDestino,
                NombreDestinatario = s.NombreDestinatario,
                Monto = s.Monto,
                Descripcion = s.Descripcion,
                Fecha = s.Fecha,
                Estado = s.Estado,
            });

            return Ok(dto);
        }
        [HttpPost("sincronizar")]
        public async Task<IActionResult> Sincronizar([FromBody] ApiSincronizarRequest request)
        {
            var resultado = await _sinpeService.SincronizarSinpeAsync(request.IDSinpe);
            var response = new ApiResponse
            {
                Valido = resultado,
                Mensaje = resultado ? " El SINPE fue sincronizado correctamente" : "Se dio un error al sincronizar el SINPE"
            };
            return Ok(response);
        }

        [HttpPost("recibir")]
        public async Task<IActionResult> Recibir([FromBody] ApiRecibirSinpeRequest request)
        {
            var caja = await _cajaService.ObtenerTelefonoAsync(request.TelefonoCaja);
            if (caja == null) return NotFound(new ApiResponse { Valido = false, Mensaje = "Caja no encontrada" });

            var config = await _configService.ObtenerComercioAsync(caja.IDComercio);
            if(!config.TipoConfiguracion.HasValue || (config.TipoConfiguracion != TipoConfiguracion.Externa && config.TipoConfiguracion != TipoConfiguracion.Ambos))
            {
                return Unauthorized(new ApiResponse
                {
                    Valido = false,
                    Mensaje = "Este comercio no posee una configuración externa"
                });
            }
            var sinpe = new LosPatitos.Models.Sinpe
            {
                TelefonoOrigen = request.TelefonoOrigen,
                NombreOrigen = request.NombreOrigen,
                TelefonoDestino = request.TelefonoDestinatario,
                NombreDestinatario = request.NombreDestinatario,
                Monto = request.Monto,
                Descripcion = request.Descripcion,
                IDCaja = caja.IDCaja,
                Estado = false
            };

            var exito = await _sinpeService.RegistrarPagoAsync(sinpe);

            return Ok(new ApiResponse
            {
                Valido = exito,
                Mensaje = exito ? "El SINPE se recibió correctamente" : "Se dio un error al registrar el SINPE"
            });
        }
    }
}
