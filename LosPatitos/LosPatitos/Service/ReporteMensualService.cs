using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.EntityFrameworkCore;

namespace LosPatitos.Service
{
    public class ReporteMensualService : IReporteMensualService
    {
        private readonly AppDbContext _context;

        public ReporteMensualService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<ReporteMensualListaViewModel>> ObtenerListadoAsync()
        {
            return await _context.ReportesMensuales
                .Include(r => r.Comercio)
                .Select(r => new ReporteMensualListaViewModel
                {
                    Comercio = r.Comercio.Nombre,
                    CantidadCajas = r.CantidadCajas,
                    TotalRecaudado = r.TotalRecaudado,
                    CantidadSINPES = r.CantidadSINPES,
                    TotalComision = r.TotalComision,
                    FechaReporte = r.FechaReporte
                }).ToListAsync();
        }

        public async Task GenerarReportesAsync()
        {
            var hoy = DateTime.Now;
            int mes = hoy.Month;
            int año = hoy.Year;
            var comercios = await _context.Comercios.ToListAsync();

            foreach (var comercio in comercios)
            {
                var cajas = await _context.Cajas
                    .Where(c => c.IDComercio == comercio.IDComercio)
                    .ToListAsync();

                int cantidadCajas = cajas.Count;
                var sinpes = await _context.Sinpes
                    .Where(s => s.IDComercio == comercio.IDComercio &&
                                s.Fecha.Month == mes &&
                                s.Fecha.Year == año)
                    .ToListAsync();

                int cantidadSinpes = sinpes.Count;
                decimal totalRecaudado = sinpes.Sum(s => s.Monto);
                var config = await _context.ConfiguracionComercios
                    .FirstOrDefaultAsync(c => c.IDComercio == comercio.IDComercio);

                decimal porcentaje = config != null ? config.Comision / 100 : 0;
                decimal totalComision = totalRecaudado * porcentaje;
                var reportajeExistente = await _context.ReportesMensuales
                    .FirstOrDefaultAsync(r =>
                        r.IDComercio == comercio.IDComercio &&
                        r.MesReporte == mes &&
                        r.AñoReporte == año);

                if (reportajeExistente == null)
                {
                    _context.ReportesMensuales.Add(new ReporteMensual
                    {
                        IDComercio = comercio.IDComercio,
                        CantidadCajas = cantidadCajas,
                        CantidadSINPES = cantidadSinpes,
                        TotalRecaudado = totalRecaudado,
                        TotalComision = totalComision,
                        FechaReporte = hoy,
                        MesReporte = mes,
                        AñoReporte = año
                    });
                }
                else
                {
                    reportajeExistente.CantidadCajas = cantidadCajas;
                    reportajeExistente.CantidadSINPES = cantidadSinpes;
                    reportajeExistente.TotalRecaudado = totalRecaudado;
                    reportajeExistente.TotalComision = totalComision;
                    reportajeExistente.FechaReporte = hoy;
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
