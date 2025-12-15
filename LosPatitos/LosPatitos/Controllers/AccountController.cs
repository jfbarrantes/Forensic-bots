using Microsoft.AspNetCore.Mvc;
using LosPatitos.Models;
using LosPatitos.Service;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using LosPatitos.Data;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using LosPatitos.Helpers;

namespace LosPatitos.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly AppDbContext _context;
        private readonly ILogger<AccountController> _logger;

        public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, AppDbContext context, ILogger<AccountController> logger)            
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByEmailAsync(model.Correo);
            if (user == null)
            {
                _logger.LogWarning("Fallo al loguearse: este usuario no existe ({Correo})", model.Correo);
                ModelState.AddModelError("", "El usuario o la contraseña son incorrectos");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                false,
                false
            );

            if (!result.Succeeded)
            {
                _logger.LogWarning("El login falló: contraseña incorrecta ({Correo})", model.Correo);
                ModelState.AddModelError("", "El usuario o la contraseña son incorrectos");
                return View(model);
            }

            _logger.LogInformation("El login fue exitoso ({Correo})", model.Correo);
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> Registrar(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var identityUser = new IdentityUser
            {
                UserName = model.Correo,
                Email = model.Correo
            };

            var result = await _userManager.CreateAsync(identityUser, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View(model);
            }

            await _userManager.AddToRoleAsync(identityUser, model.Rol);

            var usuarioDB = _context.Usuarios.FirstOrDefault(u => u.Correo == model.Correo);

            if (usuarioDB == null)
            {
                usuarioDB = new Usuario
                {
                    Correo = model.Correo,
                    Nombres = model.Nombres,
                    PrimerApellido = model.PrimerApellido,
                    SegundoApellido = model.SegundoApellido,
                    Identificacion = model.Identificacion,
                    IDComercio = model.IDComercio,
                    IDNetUser = Guid.Parse(identityUser.Id),
                    Estado = true
                };

                _context.Usuarios.Add(usuarioDB);
            }
            else
            {
                usuarioDB.IDNetUser = Guid.Parse(identityUser.Id);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Login", "Account");
        }


        [HttpPost]
        [Route("api/auth/token")]
        public IActionResult GenerateToken([FromBody] ApiLoginViewModel model)
        {
            var config = _context.ConfiguracionComercios
                .FirstOrDefault(c => c.IDComercio == model.IDComercio);

            if (config == null ||
                (config.TipoConfiguracion != TipoConfiguracion.Externa &&
                 config.TipoConfiguracion != TipoConfiguracion.Ambos))
            {
                return Unauthorized();
            }

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, model.IDComercio.ToString()),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(StartupHelper.JwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: StartupHelper.JwtIssuer,
                audience: StartupHelper.JwtAudience,
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }


        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
