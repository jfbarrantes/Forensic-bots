using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.EntityFrameworkCore;

namespace LosPatitos.Service
{
    public class CajaService : ICajaService
    {
        private readonly AppDbContext _context;

        public CajaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Caja>> ObtenerCajasComercioAsync(int idComercio)
        {
            return await _context.Cajas
                .Where(c => c.IDComercio == idComercio)
                .ToListAsync();
        }

        public async Task<Caja> ObtenerIDAsync(int id)
        {
            return await _context.Cajas.FindAsync(id);
        }

        public async Task<bool> RegistrarCajaAsync(Caja model)
        {
            try
            {
                if (await _context.Cajas.AnyAsync(c => c.Nombre == model.Nombre && c.IDComercio == model.IDComercio))
                {
                    throw new Exception("ERROR: Perdón pero ya existe una caja con este nombre.");
                }

                if (await _context.Cajas.AnyAsync(c => c.TelefonoSINPE == model.TelefonoSINPE && c.Estado == true))
                {
                    throw new Exception("ERROR: Ya existe una caja activa con este SINPE activo.");
                }

                model.Registro = DateTime.Now;
                model.Estado = true;

                _context.Cajas.Add(model);
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(" ERROR AL REGISTRAR CAJA");
                Console.WriteLine($"FECHA: {DateTime.Now}");
                Console.WriteLine($"MENSAJE: {ex.Message}");
                Console.WriteLine($"INNER: {ex.InnerException?.Message}");
                Console.WriteLine("STACKTRACE:");
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine("DATOS RECIBIDOS ");
                Console.WriteLine($"IDComercio: {model.IDComercio}");
                Console.WriteLine($"Nombre: {model.Nombre}");
                Console.WriteLine($"Descripcion: {model.Descripcion}");
                Console.WriteLine($"TelefonoSINPE: {model.TelefonoSINPE}");
                Console.WriteLine($"Estado: {model.Estado}");

                _context.BitacoraEventos.Add(new BitacoraEvento
                {
                    TablaEvento = "Cajas",
                    TipoEvento = "INSERT_ERROR",
                    FechaEvento = DateTime.Now,
                    DescripcionEvento = ex.Message,
                    StackTrace = ex.StackTrace,
                    DatosPosteriores = System.Text.Json.JsonSerializer.Serialize(model)
                });

                await _context.SaveChangesAsync();
                return false;
            }

        }

        public async Task<bool> ActualizarCajaAsync(Caja model)
        {
            var caja = await _context.Cajas.FindAsync(model.IDCaja);
            if (caja == null)
            {
                return false;
            }    

            if (await _context.Cajas.AnyAsync(c => c.Nombre == model.Nombre && c.IDComercio == model.IDComercio && c.IDCaja != model.IDCaja))
            {
                return false;
            }

            if (await _context.Cajas.AnyAsync(c => c.TelefonoSINPE == model.TelefonoSINPE && c.Estado == true && c.IDCaja != model.IDCaja))
            {
                return false;
            }

            caja.Nombre = model.Nombre;
            caja.Descripcion = model.Descripcion;
            caja.TelefonoSINPE = model.TelefonoSINPE;
            caja.Estado = model.Estado;
            caja.Modificacion = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> EliminarCajaAsync(int id)
        {
            var caja = await _context.Cajas.FindAsync(id);
            if (caja == null)
            {
                return false;
            }

            _context.Cajas.Remove(caja);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<SinpeListaViewModel>> ObtenerSinpesCajaAsync(int id)
        {
            return await _context.Sinpes
                .Where(s => s.IDCaja == id)
                .Select(s => new SinpeListaViewModel
                {
                    ID = s.ID,
                    TelefonoOrigen = s.TelefonoOrigen,
                    NombreOrigen = s.NombreOrigen,
                    Monto = s.Monto,
                    Fecha = s.Fecha,
                    Estado = s.Estado,
                })
                .ToListAsync();
            }

        public async Task SincronizarSinpeAsync(int idSinpe)
        {
            var sinpe = await _context.Sinpes.FindAsync(idSinpe);

            if (sinpe != null && !sinpe.Estado)
            {
                sinpe.Estado = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Caja> ObtenerTelefonoAsync(string telefono)
        {
            return await _context.Cajas.FirstOrDefaultAsync(c => c.TelefonoSINPE == telefono);
        }
    }
}
