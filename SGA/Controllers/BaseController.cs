using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SGA.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var usuarioId = HttpContext.Session.GetString("UsuarioId");
            if (string.IsNullOrEmpty(usuarioId))
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }
            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            ViewBag.UsuarioRol = HttpContext.Session.GetString("UsuarioRol");
            base.OnActionExecuting(context);
        }

        protected string UsuarioRol => HttpContext.Session.GetString("UsuarioRol") ?? "";
        protected int UsuarioId => int.Parse(HttpContext.Session.GetString("UsuarioId") ?? "0");

        protected bool EsAdmin => UsuarioRol == "Administrador";
        protected bool EsDocente => UsuarioRol == "Docente";
        protected bool EsEstudiante => UsuarioRol == "Estudiante";
        protected bool EsAdministrativo => UsuarioRol == "Administrativo";
    }
}
