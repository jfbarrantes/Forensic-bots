using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.EntityFrameworkCore;

namespace LosPatitos.Service
{
    public class ConfiguracionComercioService : IConfiguracionComercioService
    {
        private readonly AppDbContext _context;
        public ConfiguracionComercioService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<ConfiguracionComercioListaViewModel>> ObtenerListadoAsync()
        {
            var configuraciones = await _context.ConfiguracionComercios
                .Include(c => c.Comercio)
                .ToListAsync();

            return configuraciones.Select(c => new ConfiguracionComercioListaViewModel
            {
                IDConfiguracion = c.IDConfiguracion,
                Comercio = c.Comercio.Nombre,
                TipoConfiguracion = c.TipoConfiguracion switch
                {
                    TipoConfiguracion.Plataforma => "Plataforma",
                    TipoConfiguracion.Externa => "Externa",
                    TipoConfiguracion.Ambos => "Ambas",
                    _ => "Desconocido"
                },
                Comision = c.Comision,
                Registro = c.Registro,
                Modificacion = c.Modificacion,
                Estado = c.Estado == EstadoConfiguracion.Activo ? "Activo" : "Inactivo"
            }).ToList();
        }

        public async Task<bool> ExisteConfiguracionAsync(int idComercio)
        {
            return await _context.ConfiguracionComercios
                .AnyAsync(c => c.IDComercio == idComercio);
        }

        public async Task<bool> RegistrarAsync(ConfiguracionComercioCreateViewModel model)
        {
            if (await ExisteConfiguracionAsync(model.IDComercio))
            {
                return false;
            }

            var configuracion = new ConfiguracionComercio
            {
                IDComercio = model.IDComercio,
                TipoConfiguracion = model.TipoConfiguracion,
                Comision = model.Comision,
                Registro = DateTime.Now,
                Estado = EstadoConfiguracion.Activo
            };

            _context.ConfiguracionComercios.Add(configuracion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ConfiguracionComercioEditViewModel> ObtenerIDAsync(int id)
        {
            var configuracion = await _context.ConfiguracionComercios
                .FindAsync(id);

            if (configuracion == null)
            {
                return null;
            }

            return new ConfiguracionComercioEditViewModel
            {
                IDConfiguracion = configuracion.IDConfiguracion,
                TipoConfiguracion = configuracion.TipoConfiguracion,
                Comision = configuracion.Comision,
                Estado = configuracion.Estado
            };
        }

        public async Task<bool> ActualizarAsync(ConfiguracionComercioEditViewModel model)
        {
            var configuracion = await _context.ConfiguracionComercios
                .FindAsync(model.IDConfiguracion);

            if (configuracion == null)
            {
                return false;
            }

            configuracion.TipoConfiguracion = model.TipoConfiguracion;
            configuracion.Comision = model.Comision;
            configuracion.Estado = model.Estado;
            configuracion.Modificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ConfiguracionComercio?> ObtenerComercioAsync(int idComercio)
        {
            return await _context.ConfiguracionComercios
                .FirstOrDefaultAsync(c => c.IDComercio == idComercio);
        }
    }
}
