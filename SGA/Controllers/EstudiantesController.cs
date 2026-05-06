using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGA.Data;
using SGA.Models;
using SGA.Services;

namespace SGA.Controllers
{
    public class EstudiantesController : BaseController
    {
        private readonly IEstudianteService _svc;
        private readonly SgaDbContext _db;
        public EstudiantesController(IEstudianteService svc, SgaDbContext db) { _svc = svc; _db = db; }

        public async Task<IActionResult> Index()
        {
            if (!EsAdmin && !EsAdministrativo && !EsDocente)
                return RedirectToAction("AccesoDenegado", "Account");
            return View(await _svc.GetTodosAsync());
        }

        [HttpGet]
        public IActionResult Crear()
        {
            if (!EsAdmin && !EsAdministrativo) return RedirectToAction("AccesoDenegado", "Account");
            return View(new Estudiante());
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Estudiante model)
        {
            if (!EsAdmin && !EsAdministrativo) return RedirectToAction("AccesoDenegado", "Account");
            if (!ModelState.IsValid) return View(model);
            var (ok, msg) = await _svc.CrearAsync(model);
            TempData[ok ? "Success" : "Error"] = msg;
            return ok ? RedirectToAction("Index") : View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            if (!EsAdmin && !EsAdministrativo) return RedirectToAction("AccesoDenegado", "Account");
            var e = await _svc.GetByIdAsync(id);
            if (e == null) return NotFound();
            return View(e);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Estudiante model)
        {
            if (!EsAdmin && !EsAdministrativo) return RedirectToAction("AccesoDenegado", "Account");
            var (ok, msg) = await _svc.EditarAsync(model);
            TempData[ok ? "Success" : "Error"] = msg;
            return ok ? RedirectToAction("Index") : View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EsAdmin) return RedirectToAction("AccesoDenegado", "Account");
            var (ok, msg) = await _svc.EliminarAsync(id);
            TempData[ok ? "Success" : "Error"] = msg;
            return RedirectToAction("Index");
        }

        // Para Admin/Docente: ver historial de cualquier estudiante por id
        public async Task<IActionResult> Historial(int id)
        {
            var vm = await _svc.GetHistorialAsync(id);
            return View(vm);
        }

        // Para Estudiante: ver sus propias notas sin necesitar conocer su id
        public async Task<IActionResult> MisNotas()
        {
            if (!EsEstudiante) return RedirectToAction("AccesoDenegado", "Account");

            var correo = HttpContext.Session.GetString("UsuarioCorreo");
            var est = await _db.Estudiantes.FirstOrDefaultAsync(e => e.Correo == correo);

            if (est == null)
            {
                // Intentar por nombre si el correo no coincide
                var nombre = HttpContext.Session.GetString("UsuarioNombre")?.Split(' ')[0] ?? "";
                est = await _db.Estudiantes.FirstOrDefaultAsync(e => e.Nombre == nombre);
            }

            if (est == null)
            {
                TempData["Error"] = "No se encontró tu registro de estudiante. Contacta al administrador.";
                return RedirectToAction("Index", "Home");
            }

            var vm = await _svc.GetHistorialAsync(est.Id);
            return View("Historial", vm);
        }
    }
}
