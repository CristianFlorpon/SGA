using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGA.Data;
using SGA.Models;

namespace SGA.Controllers
{
    public class AdminController : BaseController
    {
        private readonly SgaDbContext _db;
        public AdminController(SgaDbContext db) { _db = db; }

        private IActionResult SoloAdmin()
        {
            if (!EsAdmin) return RedirectToAction("AccesoDenegado", "Account");
            return null!;
        }

        // ── Usuarios ──
        public async Task<IActionResult> Usuarios()
        {
            var r = SoloAdmin(); if (r != null) return r;
            return View(await _db.Usuarios.OrderBy(u => u.Rol).ToListAsync());
        }

        [HttpGet]
        public IActionResult CrearUsuario()
        {
            var r = SoloAdmin(); if (r != null) return r;
            return View(new Usuario());
        }

        [HttpPost]
        public async Task<IActionResult> CrearUsuario(Usuario model, string password)
        {
            var r = SoloAdmin(); if (r != null) return r;
            if (await _db.Usuarios.AnyAsync(u => u.Correo == model.Correo))
            {
                TempData["Error"] = "Ya existe un usuario con ese correo.";
                return View(model);
            }
            model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
            model.FechaCreacion = DateTime.Now;
            model.Activo = true;
            _db.Usuarios.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Usuario creado correctamente.";
            return RedirectToAction("Usuarios");
        }

        [HttpPost]
        public async Task<IActionResult> ToggleUsuario(int id)
        {
            var r = SoloAdmin(); if (r != null) return r;
            if (id == UsuarioId) { TempData["Error"] = "No puedes deshabilitarte a ti mismo."; return RedirectToAction("Usuarios"); }
            var u = await _db.Usuarios.FindAsync(id);
            if (u != null) { u.Activo = !u.Activo; await _db.SaveChangesAsync(); }
            TempData["Success"] = "Estado del usuario actualizado.";
            return RedirectToAction("Usuarios");
        }

        // ── Materias ──
        public async Task<IActionResult> Materias()
        {
            var r = SoloAdmin(); if (r != null) return r;
            return View(await _db.Materias.Include(m => m.Docente).ToListAsync());
        }

        [HttpGet]
        public async Task<IActionResult> CrearMateria()
        {
            var r = SoloAdmin(); if (r != null) return r;
            ViewBag.Docentes = await _db.Usuarios.Where(u => u.Rol == Rol.Docente && u.Activo).ToListAsync();
            return View(new Materia());
        }

        [HttpPost]
        public async Task<IActionResult> CrearMateria(Materia model)
        {
            var r = SoloAdmin(); if (r != null) return r;
            if (await _db.Materias.AnyAsync(m => m.Codigo == model.Codigo))
            {
                TempData["Error"] = "Ya existe una materia con ese código.";
                return View(model);
            }
            model.Activa = true;
            _db.Materias.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Materia creada correctamente.";
            return RedirectToAction("Materias");
        }

        // ── Períodos ──
        public async Task<IActionResult> Periodos()
        {
            var r = SoloAdmin(); if (r != null) return r;
            return View(await _db.Periodos.OrderByDescending(p => p.FechaInicio).ToListAsync());
        }

        [HttpGet]
        public IActionResult CrearPeriodo()
        {
            var r = SoloAdmin(); if (r != null) return r;
            return View(new PeriodoAcademico());
        }

        [HttpPost]
        public async Task<IActionResult> CrearPeriodo(PeriodoAcademico model)
        {
            var r = SoloAdmin(); if (r != null) return r;
            model.Activo = true;
            _db.Periodos.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Período creado correctamente.";
            return RedirectToAction("Periodos");
        }

        [HttpPost]
        public async Task<IActionResult> TogglePeriodo(int id)
        {
            var r = SoloAdmin(); if (r != null) return r;
            var p = await _db.Periodos.FindAsync(id);
            if (p != null) { p.Activo = !p.Activo; await _db.SaveChangesAsync(); }
            return RedirectToAction("Periodos");
        }

        // ── Reportes / Auditoría ──
        public async Task<IActionResult> Auditoria()
        {
            var r = SoloAdmin(); if (r != null) return r;
            return View(await _db.AuditoriaCalificaciones.OrderByDescending(a => a.FechaModificacion).Take(100).ToListAsync());
        }
    }
}
