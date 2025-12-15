using LosPatitos.Data;
using LosPatitos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LosPatitos.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Select(u => new Usuario
                {
                    IDUsuario = u.IDUsuario,
                    Nombres = u.Nombres,
                    PrimerApellido = u.PrimerApellido,
                    SegundoApellido = u.SegundoApellido,
                    Identificacion = u.Identificacion,
                    Correo = u.Correo,
                    Registro = u.Registro,
                    Modificacion = u.Modificacion,
                    Estado = u.Estado,
                })
                .ToListAsync();

            return View(usuarios);

        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioCrearViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Comercios = await _context.Comercios.ToListAsync();
                return View(model);
            }

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.Identificacion == model.Identificacion);

            if (existe)
            {
                ModelState.AddModelError("", "Perdón pero ya existe un usuario con esta identificación");
                ViewBag.Comercios = await _context.Comercios.ToListAsync();
                return View(model);
            }

            var usuario = new Usuario
            {
                IDComercio = model.IDComercio,
                Nombres = model.Nombres,
                PrimerApellido = model.PrimerApellido,
                SegundoApellido = model.SegundoApellido,
                Identificacion = model.Identificacion,
                Correo = model.Correo,
                Registro = DateTime.Now,
                Estado = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }

            var model = new UsuarioEditViewModel
            {
                IDUsuario = usuario.IDUsuario,
                Nombres = usuario.Nombres,
                PrimerApellido = usuario.PrimerApellido,
                SegundoApellido = usuario.SegundoApellido,
                Identificacion = usuario.Identificacion,
                Correo = usuario.Correo,
                Estado = usuario.Estado
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UsuarioEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _context.Usuarios.FindAsync(model.IDUsuario);
            if (usuario == null)
            {
                return NotFound();
            }

            usuario.Nombres = model.Nombres;
            usuario.PrimerApellido = model.PrimerApellido;
            usuario.SegundoApellido = model.SegundoApellido;
            usuario.Identificacion = model.Identificacion;
            usuario.Correo = model.Correo;
            usuario.Estado = model.Estado;
            usuario.Modificacion = DateTime.Now;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }   
}
