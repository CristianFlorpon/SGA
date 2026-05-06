using System.ComponentModel.DataAnnotations;

namespace SGA.Models
{
    public enum Rol { Administrador, Docente, Estudiante, Administrativo }

    public class Usuario
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; } = "";
        [Required] public string Apellido { get; set; } = "";
        [Required, EmailAddress] public string Correo { get; set; } = "";
        [Required] public string PasswordHash { get; set; } = "";
        public Rol Rol { get; set; }
        public bool Activo { get; set; } = true;
        public int IntentosLogin { get; set; } = 0;
        public DateTime? BloqueoHasta { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
        public string NombreCompleto => $"{Nombre} {Apellido}";
    }

    public class Estudiante
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; } = "";
        [Required] public string Apellido { get; set; } = "";
        [Required] public string Cedula { get; set; } = "";
        [Required, EmailAddress] public string Correo { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Carrera { get; set; } = "";
        public DateTime FechaNacimiento { get; set; }
        public bool Activo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public string CodigoEstudiante { get; set; } = "";
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }

    public class Materia
    {
        public int Id { get; set; }
        [Required] public string Codigo { get; set; } = "";
        [Required] public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public int CupoMaximo { get; set; } = 30;
        public int Creditos { get; set; } = 3;
        public bool Activa { get; set; } = true;
        public int? DocenteId { get; set; }
        public Usuario? Docente { get; set; }
        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }

    public class PeriodoAcademico
    {
        public int Id { get; set; }
        [Required] public string Nombre { get; set; } = "";
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Activo { get; set; } = true;
        public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
    }

    public class Inscripcion
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public Estudiante? Estudiante { get; set; }
        public int MateriaId { get; set; }
        public Materia? Materia { get; set; }
        public int PeriodoId { get; set; }
        public PeriodoAcademico? Periodo { get; set; }
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;
        public bool Activa { get; set; } = true;
        public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();
    }

    public class Calificacion
    {
        public int Id { get; set; }
        public int InscripcionId { get; set; }
        public Inscripcion? Inscripcion { get; set; }
        public string PeriodoEvaluativo { get; set; } = ""; // Parcial1, Parcial2, Final
        public decimal Nota { get; set; }
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public int RegistradoPorId { get; set; }
        public string? Justificacion { get; set; }
    }

    public class AuditoriaCalificacion
    {
        public int Id { get; set; }
        public int CalificacionId { get; set; }
        public decimal NotaAnterior { get; set; }
        public decimal NotaNueva { get; set; }
        public string Justificacion { get; set; } = "";
        public int ModificadoPorId { get; set; }
        public string ModificadoPor { get; set; } = "";
        public DateTime FechaModificacion { get; set; } = DateTime.Now;
    }

    // ViewModels
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo inválido")]
        public string Correo { get; set; } = "";
        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }

    public class DashboardViewModel
    {
        public int TotalEstudiantes { get; set; }
        public int TotalMaterias { get; set; }
        public int TotalInscripciones { get; set; }
        public int TotalDocentes { get; set; }
        public string PeriodoActivo { get; set; } = "";
        public List<MateriaResumen> MateriasConCupo { get; set; } = new();
    }

    public class MateriaResumen
    {
        public string Nombre { get; set; } = "";
        public int Inscritos { get; set; }
        public int CupoMaximo { get; set; }
    }

    public class HistorialEstudianteViewModel
    {
        public Estudiante? Estudiante { get; set; }
        public List<HistorialMateria> Materias { get; set; } = new();
        public decimal PromedioAcumulado { get; set; }
    }

    public class HistorialMateria
    {
        public string NombreMateria { get; set; } = "";
        public string CodigoMateria { get; set; } = "";
        public string Periodo { get; set; } = "";
        public decimal? Parcial1 { get; set; }
        public decimal? Parcial2 { get; set; }
        public decimal? Final { get; set; }
        public decimal? Promedio { get; set; }
        public string Estado => Promedio.HasValue ? (Promedio >= 5.1m ? "Aprobado" : "Reprobado") : "En Curso";
    }

    public class RegistrarNotaViewModel
    {
        public int MateriaId { get; set; }
        public int PeriodoId { get; set; }
        public string PeriodoEvaluativo { get; set; } = "";
        public List<NotaEstudiante> Notas { get; set; } = new();
        public List<Materia> Materias { get; set; } = new();
        public List<PeriodoAcademico> Periodos { get; set; } = new();
    }

    public class NotaEstudiante
    {
        public int InscripcionId { get; set; }
        public int EstudianteId { get; set; }
        public string NombreEstudiante { get; set; } = "";
        public decimal? NotaActual { get; set; }
        public decimal? NotaNueva { get; set; }
        public string? Justificacion { get; set; }
    }
}
