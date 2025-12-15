using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.EntityFrameworkCore;

namespace LosPatitos.Service
{
    public class UsuarioService : IUsuarioService
    {
        private readonly AppDbContext _context;
        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> ListarAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Comercio)
                .ToListAsync();
        }

        public async Task<bool> ExisteIdentificacionAsync(string identificacion)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.Identificacion == identificacion);
        }

        public async Task CrearAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task<Usuario> ObtenerIDAsync(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task EditarAsync(Usuario usuario)
        {
            usuario.Modificacion = DateTime.Now;
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
