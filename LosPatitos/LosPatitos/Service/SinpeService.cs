using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LosPatitos.Service
{
    public class SinpeService : ISinpeService
    {
        private readonly AppDbContext _context;

        public SinpeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> RegistrarPagoAsync(Sinpe model)
        {
            var caja = await _context.Cajas.FirstOrDefaultAsync(c => c.TelefonoSINPE == model.TelefonoDestino && c.Estado == true);
            if (caja == null)
            {
                return false;
            }
            
            if (caja.IDCaja.HasValue)
            {
                model.IDCaja = caja.IDCaja.Value;
            }
            else
            {
                throw new Exception("La caja no posee un ID");
            }

                _context.Sinpes.Add(model);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Sinpe>> ObtenerCajaAsync(int idCaja)
        {
            return await _context.Sinpes
                .Where(s => s.IDCaja == idCaja)
                .OrderByDescending(s => s.IDCaja)
                .ToListAsync();
        }

        public async Task<bool> SincronizarSinpeAsync(int idSinpe)
        {
            var sinpe = await _context.Sinpes.FindAsync(idSinpe);

            if (sinpe == null || sinpe.Estado)
            {
                return false;
            }

            sinpe.Estado = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
