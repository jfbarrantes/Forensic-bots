using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.EntityFrameworkCore;

namespace LosPatitos.Service
{
    public class BitacoraService : IBitacoraService
    {
        private readonly AppDbContext _context;

        public BitacoraService(AppDbContext context)
        {
            _context = context;
        }

        public async Task RegistrarEventoAsync(BitacoraEvento evento)
        {
            _context.BitacoraEventos.Add(evento);
            await _context.SaveChangesAsync();
        }

        public async Task<List<BitacoraEvento>> ObtenerEventosAsync()
        {
            return await _context.BitacoraEventos
                                 .AsNoTracking()
                                 .OrderByDescending(e => e.FechaEvento)
                                 .ToListAsync();
        }
    }
}
