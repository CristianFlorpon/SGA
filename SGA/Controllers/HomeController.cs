using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SGA.Data;
using SGA.Models;

namespace SGA.Controllers
{
    public class HomeController : BaseController
    {
        private readonly SgaDbContext _db;
        public HomeController(SgaDbContext db) { _db = db; }

        public async Task<IActionResult> Index()
        {
            var periodoActivo = await _db.Periodos.FirstOrDefaultAsync(p => p.Activo);
            var materias = await _db.Materias.Include(m => m.Inscripciones).Where(m => m.Activa).ToListAsync();

            var vm = new DashboardViewModel
            {
                TotalEstudiantes = await _db.Estudiantes.CountAsync(e => e.Activo),
                TotalMaterias = await _db.Materias.CountAsync(m => m.Activa),
                TotalInscripciones = periodoActivo != null ? await _db.Inscripciones.CountAsync(i => i.PeriodoId == periodoActivo.Id && i.Activa) : 0,
                TotalDocentes = await _db.Usuarios.CountAsync(u => u.Rol == Rol.Docente && u.Activo),
                PeriodoActivo = periodoActivo?.Nombre ?? "Sin período activo",
                MateriasConCupo = materias.Select(m => new MateriaResumen
                {
                    Nombre = m.Nombre,
                    Inscritos = periodoActivo != null ? m.Inscripciones.Count(i => i.PeriodoId == periodoActivo.Id && i.Activa) : 0,
                    CupoMaximo = m.CupoMaximo
                }).ToList()
            };
            return View(vm);
        }
    }
}
