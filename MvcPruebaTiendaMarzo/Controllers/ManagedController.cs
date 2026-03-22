using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using MvcPruebaTiendaMarzo.Models;
using MvcPruebaTiendaMarzo.Repositories;
using System.Security.Claims;

namespace MvcPruebaTiendaMarzo.Controllers
{
    public class ManagedController : Controller
    {
        private RepositoryTienda repo;
        public ManagedController(RepositoryTienda repo)
        {
            this.repo = repo;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            Usuario user = await this.repo.LoginUsuarioAsync(email, password);
            if (user != null)
            {
                ClaimsIdentity identity = new ClaimsIdentity(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        ClaimTypes.Name, ClaimTypes.Role
                    );
                Claim claimName = new Claim(ClaimTypes.Name, user.Nombre);
                identity.AddClaim(claimName);
                Claim claimId = new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString());
                identity.AddClaim(claimId);
                Claim claimApellidos = new Claim("Apellidos", user.Apellidos);
                identity.AddClaim(claimApellidos);
                Claim claimEmail = new Claim("Email", user.Email);
                identity.AddClaim(claimEmail); 
                Claim claimPassword = new Claim("Password", user.Password);
                identity.AddClaim(claimPassword); 
                Claim claimRole = new Claim(ClaimTypes.Role, user.Rol);
                identity.AddClaim(claimRole); 

                ClaimsPrincipal principal = new ClaimsPrincipal(identity);
                 
                
                await HttpContext.SignInAsync
                    (CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);
                return RedirectToAction("Perfil", "Usuarios");
            }
            else
            {
                ViewData["MENSAJE"] = "Credenciales incorrectas";
                return View();
            }
        }
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync
            (CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}
