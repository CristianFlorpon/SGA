using Microsoft.EntityFrameworkCore;
using SGA.Models;

namespace SGA.Data
{
    public class SgaDbContext : DbContext
    {
        public SgaDbContext(DbContextOptions<SgaDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<PeriodoAcademico> Periodos { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }
        public DbSet<Calificacion> Calificaciones { get; set; }
        public DbSet<AuditoriaCalificacion> AuditoriaCalificaciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Inscripcion>()
                .HasIndex(i => new { i.EstudianteId, i.MateriaId, i.PeriodoId })
                .IsUnique();

            modelBuilder.Entity<Materia>()
                .Property(m => m.DocenteId)
                .IsRequired(false);

            // Seed: Admin por defecto
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 1,
                Nombre = "Administrador",
                Apellido = "Sistema",
                Correo = "admin@sga.edu.bo",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Rol = Rol.Administrador,
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 1)
            });

            // Seed: Docente demo
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 2,
                Nombre = "Pablo",
                Apellido = "Moscoso",
                Correo = "docente@sga.edu.bo",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Docente123!"),
                Rol = Rol.Docente,
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 1)
            });

            // Seed: Estudiante demo
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 3,
                Nombre = "Soledad",
                Apellido = "Peralta",
                Correo = "estudiante@sga.edu.bo",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Estudiante123!"),
                Rol = Rol.Estudiante,
                Activo = true,
                FechaCreacion = new DateTime(2026, 1, 1)
            });

            // Seed: Periodo
            modelBuilder.Entity<PeriodoAcademico>().HasData(new PeriodoAcademico
            {
                Id = 1,
                Nombre = "Primer Semestre 2026",
                FechaInicio = new DateTime(2026, 1, 15),
                FechaFin = new DateTime(2026, 6, 30),
                Activo = true
            });

            // Seed: Materias
            modelBuilder.Entity<Materia>().HasData(
                new Materia { Id = 1, Codigo = "IS-101", Nombre = "Ingeniería de Software I", Creditos = 4, CupoMaximo = 30, Activa = true, DocenteId = 2 },
                new Materia { Id = 2, Codigo = "BD-201", Nombre = "Base de Datos I", Creditos = 4, CupoMaximo = 30, Activa = true, DocenteId = 2 },
                new Materia { Id = 3, Codigo = "POO-101", Nombre = "Programación Orientada a Objetos", Creditos = 3, CupoMaximo = 25, Activa = true, DocenteId = 2 },
                new Materia { Id = 4, Codigo = "ALG-101", Nombre = "Algoritmos y Estructuras de Datos", Creditos = 3, CupoMaximo = 25, Activa = true, DocenteId = null }
            );

            // Seed: Estudiante demo
            modelBuilder.Entity<Estudiante>().HasData(new Estudiante
            {
                Id = 1,
                Nombre = "Soledad",
                Apellido = "Peralta Villegas",
                Cedula = "12345678",
                Correo = "soledad@gmail.com",
                Telefono = "70000001",
                Carrera = "Ingeniería de Sistemas",
                FechaNacimiento = new DateTime(2002, 5, 10),
                Activo = true,
                CodigoEstudiante = "EST-0001",
                FechaRegistro = new DateTime(2026, 1, 10)
            });
        }
    }

    public static class DbInitializer
    {
        public static void Initialize(SgaDbContext context)
        {
            context.Database.EnsureCreated();
        }
    }
}
