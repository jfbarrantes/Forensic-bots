using LosPatitos.Data;
using LosPatitos.Service;
using Microsoft.EntityFrameworkCore;
using LosPatitos.Models;

namespace LosPatitos.Server
{
    public class ComercioService : IComercioService
    {
        private readonly AppDbContext _context;

        public ComercioService(AppDbContext context)
        {
            _context = context; 
        }

        public async Task<List<Comercio>> ObtenerTodoAsync()
        {
            return await _context.Comercios.ToListAsync();
        }

        public async Task<bool> RegistrarComercioAsync(Comercio model)
        {
            if (await _context.Comercios.AnyAsync( c => c.Identificacion == model.Identificacion))
            {
                return false;
            }

            var comercio = new Comercio
            {
                Identificacion = model.Identificacion,
                TipoIdentificacion = model.TipoIdentificacion,
                Nombre = model.Nombre,
                TipoComercio = model.TipoComercio,
                Telefono = model.Telefono,
                Correo = model.Correo,
                Direccion = model.Direccion,
                Registro = DateTime.Now,
                Estado = EstadoComercio.Actio
            };

            _context.Comercios.Add(comercio);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ComercioEditViewModel> ObtenerIDAsync(int id)
        {
            var comercio = await _context.Comercios.FindAsync(id);
            if (comercio == null)
            {
                return null;
            }

            return new ComercioEditViewModel
            {
                IDComercio = comercio.IDComercio,
                Nombre = comercio.Nombre,
                tipoComercio = comercio.TipoComercio,
                Telefono = comercio.Telefono,
                Correo = comercio.Correo,
                Direccion = comercio.Direccion,
                Estado = (comercio.Estado == EstadoComercio.Actio)
            };
        }

        public async Task<bool> ActualizarComercioAsync(ComercioEditViewModel model)
        {
            var comercio = await _context.Comercios.FindAsync(model.IDComercio);
            if (comercio == null)
            {
                return false;
            }

            comercio.Nombre = model.Nombre;
            comercio.TipoComercio = model.tipoComercio;
            comercio.Telefono = model.Telefono;
            comercio.Correo = model.Correo;
            comercio.Direccion = model.Direccion;
            comercio.Estado = model.Estado ? EstadoComercio.Actio : EstadoComercio.Inactivo;
            comercio.Modificacion = DateTime.Now;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Comercio> ObtenerDetallesAsync(int id)
        {
            return await _context.Comercios.FindAsync(id);
        }

        public async Task<bool> EliminarComercioAsync(int id)
        {
            var comercio = await _context.Comercios.FindAsync(id);
            if (comercio == null)
            {
                return false;
            }

            _context.Comercios.Remove(comercio);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
