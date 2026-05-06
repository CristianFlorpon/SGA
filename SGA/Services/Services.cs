using Microsoft.EntityFrameworkCore;
using SGA.Data;
using SGA.Models;

namespace SGA.Services
{
    public interface IAuthService
    {
        Task<Usuario?> LoginAsync(string correo, string password);
        Task<bool> CambiarPasswordAsync(int usuarioId, string nuevaPassword);
    }

    public class AuthService : IAuthService
    {
        private readonly SgaDbContext _db;
        public AuthService(SgaDbContext db) { _db = db; }

        public async Task<Usuario?> LoginAsync(string correo, string password)
        {
            var usuario = await _db.Usuarios.FirstOrDefaultAsync(u => u.Correo == correo && u.Activo);
            if (usuario == null) return null;

            if (usuario.BloqueoHasta.HasValue && usuario.BloqueoHasta > DateTime.Now)
                return null;

            if (!BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
            {
                usuario.IntentosLogin++;
                if (usuario.IntentosLogin >= 3)
                    usuario.BloqueoHasta = DateTime.Now.AddMinutes(15);
                await _db.SaveChangesAsync();
                return null;
            }

            usuario.IntentosLogin = 0;
            usuario.BloqueoHasta = null;
            await _db.SaveChangesAsync();
            return usuario;
        }

        public async Task<bool> CambiarPasswordAsync(int usuarioId, string nuevaPassword)
        {
            var u = await _db.Usuarios.FindAsync(usuarioId);
            if (u == null) return false;
            u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(nuevaPassword);
            await _db.SaveChangesAsync();
            return true;
        }
    }

    public interface IEstudianteService
    {
        Task<List<Estudiante>> GetTodosAsync();
        Task<Estudiante?> GetByIdAsync(int id);
        Task<(bool ok, string msg)> CrearAsync(Estudiante e);
        Task<(bool ok, string msg)> EditarAsync(Estudiante e);
        Task<(bool ok, string msg)> EliminarAsync(int id);
        Task<HistorialEstudianteViewModel> GetHistorialAsync(int estudianteId);
    }

    public class EstudianteService : IEstudianteService
    {
        private readonly SgaDbContext _db;
        public EstudianteService(SgaDbContext db) { _db = db; }

        public async Task<List<Estudiante>> GetTodosAsync() =>
            await _db.Estudiantes.Where(e => e.Activo).OrderBy(e => e.Apellido).ToListAsync();

        public async Task<Estudiante?> GetByIdAsync(int id) =>
            await _db.Estudiantes.FindAsync(id);

        public async Task<(bool ok, string msg)> CrearAsync(Estudiante e)
        {
            if (await _db.Estudiantes.AnyAsync(x => x.Cedula == e.Cedula && x.Activo))
                return (false, "Ya existe un estudiante con esa cédula.");

            int count = await _db.Estudiantes.CountAsync() + 1;
            e.CodigoEstudiante = $"EST-{count:D4}";
            e.FechaRegistro = DateTime.Now;
            e.Activo = true;
            _db.Estudiantes.Add(e);
            await _db.SaveChangesAsync();
            return (true, $"Estudiante registrado con código {e.CodigoEstudiante}.");
        }

        public async Task<(bool ok, string msg)> EditarAsync(Estudiante e)
        {
            var existe = await _db.Estudiantes.FindAsync(e.Id);
            if (existe == null) return (false, "Estudiante no encontrado.");
            existe.Nombre = e.Nombre;
            existe.Apellido = e.Apellido;
            existe.Correo = e.Correo;
            existe.Telefono = e.Telefono;
            existe.Carrera = e.Carrera;
            existe.FechaNacimiento = e.FechaNacimiento;
            await _db.SaveChangesAsync();
            return (true, "Datos actualizados correctamente.");
        }

        public async Task<(bool ok, string msg)> EliminarAsync(int id)
        {
            var e = await _db.Estudiantes.FindAsync(id);
            if (e == null) return (false, "Estudiante no encontrado.");
            bool tieneInscripciones = await _db.Inscripciones.AnyAsync(i => i.EstudianteId == id && i.Activa);
            if (tieneInscripciones) return (false, "El estudiante tiene inscripciones activas y no puede ser eliminado.");
            e.Activo = false;
            await _db.SaveChangesAsync();
            return (true, "Estudiante deshabilitado correctamente.");
        }

        public async Task<HistorialEstudianteViewModel> GetHistorialAsync(int estudianteId)
        {
            var estudiante = await _db.Estudiantes.FindAsync(estudianteId);
            var inscripciones = await _db.Inscripciones
                .Include(i => i.Materia)
                .Include(i => i.Periodo)
                .Include(i => i.Calificaciones)
                .Where(i => i.EstudianteId == estudianteId)
                .ToListAsync();

            var materias = inscripciones.Select(i =>
            {
                var p1 = i.Calificaciones.FirstOrDefault(c => c.PeriodoEvaluativo == "Parcial1")?.Nota;
                var p2 = i.Calificaciones.FirstOrDefault(c => c.PeriodoEvaluativo == "Parcial2")?.Nota;
                var fin = i.Calificaciones.FirstOrDefault(c => c.PeriodoEvaluativo == "Final")?.Nota;
                decimal? prom = (p1.HasValue && p2.HasValue && fin.HasValue) ? (p1 + p2 + fin) / 3 : null;
                return new HistorialMateria
                {
                    NombreMateria = i.Materia?.Nombre ?? "",
                    CodigoMateria = i.Materia?.Codigo ?? "",
                    Periodo = i.Periodo?.Nombre ?? "",
                    Parcial1 = p1, Parcial2 = p2, Final = fin, Promedio = prom
                };
            }).ToList();

            var promedios = materias.Where(m => m.Promedio.HasValue).Select(m => m.Promedio!.Value).ToList();
            decimal promAcum = promedios.Any() ? promedios.Average() : 0;

            return new HistorialEstudianteViewModel
            {
                Estudiante = estudiante,
                Materias = materias,
                PromedioAcumulado = Math.Round(promAcum, 2)
            };
        }
    }

    public interface IInscripcionService
    {
        Task<List<Materia>> GetMateriasDisponiblesAsync(int periodoId);
        Task<(bool ok, string msg)> InscribirAsync(int estudianteId, int materiaId, int periodoId);
        Task<List<Inscripcion>> GetInscripcionesEstudianteAsync(int estudianteId);
    }

    public class InscripcionService : IInscripcionService
    {
        private readonly SgaDbContext _db;
        public InscripcionService(SgaDbContext db) { _db = db; }

        public async Task<List<Materia>> GetMateriasDisponiblesAsync(int periodoId)
        {
            var materias = await _db.Materias.Include(m => m.Inscripciones)
                .Where(m => m.Activa).ToListAsync();
            return materias.Where(m => m.Inscripciones.Count(i => i.PeriodoId == periodoId && i.Activa) < m.CupoMaximo).ToList();
        }

        public async Task<(bool ok, string msg)> InscribirAsync(int estudianteId, int materiaId, int periodoId)
        {
            if (await _db.Inscripciones.AnyAsync(i => i.EstudianteId == estudianteId && i.MateriaId == materiaId && i.PeriodoId == periodoId))
                return (false, "El estudiante ya está inscrito en esta materia para este período.");

            var materia = await _db.Materias.Include(m => m.Inscripciones).FirstOrDefaultAsync(m => m.Id == materiaId);
            if (materia == null) return (false, "Materia no encontrada.");

            int inscritos = materia.Inscripciones.Count(i => i.PeriodoId == periodoId && i.Activa);
            if (inscritos >= materia.CupoMaximo) return (false, "No hay cupos disponibles en esta materia.");

            _db.Inscripciones.Add(new Inscripcion
            {
                EstudianteId = estudianteId,
                MateriaId = materiaId,
                PeriodoId = periodoId,
                FechaInscripcion = DateTime.Now,
                Activa = true
            });
            await _db.SaveChangesAsync();
            return (true, $"Inscripción registrada en {materia.Nombre}.");
        }

        public async Task<List<Inscripcion>> GetInscripcionesEstudianteAsync(int estudianteId) =>
            await _db.Inscripciones.Include(i => i.Materia).Include(i => i.Periodo).Include(i => i.Calificaciones)
                .Where(i => i.EstudianteId == estudianteId && i.Activa).ToListAsync();
    }

    public interface ICalificacionService
    {
        Task<List<NotaEstudiante>> GetNotasMateriaAsync(int materiaId, int periodoId, string periodoEval);
        Task<(bool ok, string msg)> GuardarNotasAsync(List<NotaEstudiante> notas, string periodoEval, int registradoPorId);
    }

    public class CalificacionService : ICalificacionService
    {
        private readonly SgaDbContext _db;
        public CalificacionService(SgaDbContext db) { _db = db; }

        public async Task<List<NotaEstudiante>> GetNotasMateriaAsync(int materiaId, int periodoId, string periodoEval)
        {
            var inscripciones = await _db.Inscripciones
                .Include(i => i.Estudiante)
                .Include(i => i.Calificaciones)
                .Where(i => i.MateriaId == materiaId && i.PeriodoId == periodoId && i.Activa)
                .ToListAsync();

            return inscripciones.Select(i => new NotaEstudiante
            {
                InscripcionId = i.Id,
                EstudianteId = i.EstudianteId,
                NombreEstudiante = i.Estudiante?.NombreCompleto ?? "",
                NotaActual = i.Calificaciones.FirstOrDefault(c => c.PeriodoEvaluativo == periodoEval)?.Nota
            }).ToList();
        }

        public async Task<(bool ok, string msg)> GuardarNotasAsync(List<NotaEstudiante> notas, string periodoEval, int registradoPorId)
        {
            foreach (var n in notas)
            {
                if (!n.NotaNueva.HasValue) continue;
                if (n.NotaNueva < 0 || n.NotaNueva > 10)
                    return (false, $"Nota fuera de rango (0-10) para el estudiante {n.NombreEstudiante}.");

                var existente = await _db.Calificaciones
                    .FirstOrDefaultAsync(c => c.InscripcionId == n.InscripcionId && c.PeriodoEvaluativo == periodoEval);

                if (existente != null)
                {
                    _db.AuditoriaCalificaciones.Add(new AuditoriaCalificacion
                    {
                        CalificacionId = existente.Id,
                        NotaAnterior = existente.Nota,
                        NotaNueva = n.NotaNueva.Value,
                        Justificacion = n.Justificacion ?? "Modificación",
                        ModificadoPorId = registradoPorId,
                        ModificadoPor = $"Usuario #{registradoPorId}",
                        FechaModificacion = DateTime.Now
                    });
                    existente.Nota = n.NotaNueva.Value;
                    existente.Justificacion = n.Justificacion;
                }
                else
                {
                    _db.Calificaciones.Add(new Calificacion
                    {
                        InscripcionId = n.InscripcionId,
                        PeriodoEvaluativo = periodoEval,
                        Nota = n.NotaNueva.Value,
                        FechaRegistro = DateTime.Now,
                        RegistradoPorId = registradoPorId
                    });
                }
            }
            await _db.SaveChangesAsync();
            return (true, "Calificaciones guardadas correctamente.");
        }
    }
}
