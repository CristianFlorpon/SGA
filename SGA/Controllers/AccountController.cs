using Microsoft.AspNetCore.Mvc;
using SGA.Models;
using SGA.Services;

namespace SGA.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _auth;
        public AccountController(IAuthService auth) { _auth = auth; }

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UsuarioId") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var usuario = await _auth.LoginAsync(model.Correo, model.Password);
            if (usuario == null)
            {
                ModelState.AddModelError("", "Credenciales incorrectas o cuenta bloqueada.");
                return View(model);
            }

            HttpContext.Session.SetString("UsuarioId", usuario.Id.ToString());
            HttpContext.Session.SetString("UsuarioNombre", usuario.NombreCompleto);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol.ToString());
            HttpContext.Session.SetString("UsuarioCorreo", usuario.Correo);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult AccesoDenegado() => View();
    }
}
