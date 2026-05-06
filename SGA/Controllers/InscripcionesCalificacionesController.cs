using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGA.Data;
using SGA.Models;
using SGA.Services;

namespace SGA.Controllers
{
    public class InscripcionesController : BaseController
    {
        private readonly IInscripcionService _svc;
        private readonly SgaDbContext _db;
        public InscripcionesController(IInscripcionService svc, SgaDbContext db) { _svc = svc; _db = db; }

        public async Task<IActionResult> Index()
        {
            var periodos = await _db.Periodos.Where(p => p.Activo).ToListAsync();
            ViewBag.Periodos = periodos;
            var periodoActivo = periodos.FirstOrDefault();

            if (EsEstudiante)
            {
                // Buscar estudiante vinculado al usuario actual
                var correo = HttpContext.Session.GetString("UsuarioCorreo");
                var primerNombre = HttpContext.Session.GetString("UsuarioNombre")?.Split(' ')[0] ?? "";
                var est = await _db.Estudiantes.FirstOrDefaultAsync(e => e.Correo == correo || e.Nombre == primerNombre);
                if (est == null) return View("SinEstudiante");

                ViewBag.EstudianteId = est.Id;
                var inscripciones = await _svc.GetInscripcionesEstudianteAsync(est.Id);
                var disponibles = periodoActivo != null ? await _svc.GetMateriasDisponiblesAsync(periodoActivo.Id) : new List<Materia>();
                ViewBag.MateriasDisponibles = disponibles;
                ViewBag.PeriodoActivoId = periodoActivo?.Id;
                return View("IndexEstudiante", inscripciones);
            }

            // Admin / Administrativo: ver todas
            var todas = await _db.Inscripciones
                .Include(i => i.Estudiante).Include(i => i.Materia).Include(i => i.Periodo)
                .Where(i => i.Activa).OrderByDescending(i => i.FechaInscripcion).ToListAsync();
            return View("IndexAdmin", todas);
        }

        [HttpPost]
        public async Task<IActionResult> Inscribir(int estudianteId, int materiaId, int periodoId)
        {
            var (ok, msg) = await _svc.InscribirAsync(estudianteId, materiaId, periodoId);
            TempData[ok ? "Success" : "Error"] = msg;
            return RedirectToAction("Index");
        }
    }

    public class CalificacionesController : BaseController
    {
        private readonly ICalificacionService _svc;
        private readonly SgaDbContext _db;
        public CalificacionesController(ICalificacionService svc, SgaDbContext db) { _svc = svc; _db = db; }

        public async Task<IActionResult> Index()
        {
            var vm = new RegistrarNotaViewModel
            {
                Materias = EsDocente
                    ? await _db.Materias.Where(m => m.Activa && m.DocenteId == UsuarioId).ToListAsync()
                    : await _db.Materias.Where(m => m.Activa).ToListAsync(),
                Periodos = await _db.Periodos.Where(p => p.Activo).ToListAsync()
            };
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> CargarNotas(int materiaId, int periodoId, string periodoEval)
        {
            if (!EsDocente && !EsAdmin) return RedirectToAction("AccesoDenegado", "Account");
            var notas = await _svc.GetNotasMateriaAsync(materiaId, periodoId, periodoEval);
            var materia = await _db.Materias.FindAsync(materiaId);
            var periodo = await _db.Periodos.FindAsync(periodoId);
            ViewBag.Materia = materia?.Nombre;
            ViewBag.Periodo = periodo?.Nombre;
            ViewBag.PeriodoEval = periodoEval;
            ViewBag.MateriaId = materiaId;
            ViewBag.PeriodoId = periodoId;
            return View(notas);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarNotas(List<NotaEstudiante> notas, string periodoEval)
        {
            if (!EsDocente && !EsAdmin) return RedirectToAction("AccesoDenegado", "Account");
            var (ok, msg) = await _svc.GuardarNotasAsync(notas, periodoEval, UsuarioId);
            TempData[ok ? "Success" : "Error"] = msg;
            return RedirectToAction("Index");
        }
    }
}
