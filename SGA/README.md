# Sistema de Gestión Académica (SGA)
**Universidad Privada Domingo Savio — Ingeniería de Software I**
**Docente:** Ing. Pablo Moscoso Zeballos

---

## Tecnología

- **Framework:** ASP.NET Core 8 MVC
- **Base de datos:** SQLite (archivo local `sga.db`, se crea automáticamente)
- **ORM:** Entity Framework Core
- **Autenticación:** Sesiones + BCrypt
- **Arquitectura:** 3 capas (Presentación → Lógica de Negocio → Datos)

---

## Requisitos previos

1. **.NET 8 SDK** — https://dotnet.microsoft.com/download/dotnet/8.0
2. Un terminal (PowerShell, cmd o bash)
3. No se necesita SQL Server ni ningún servidor externo

---

## Cómo ejecutar

```bash
# 1. Ir a la carpeta del proyecto
cd SGA

# 2. Restaurar dependencias
dotnet restore

# 3. Ejecutar
dotnet run
```

El sistema se abre en: **http://localhost:5000**

---

## Cuentas de prueba

| Rol           | Correo                     | Contraseña      |
|---------------|----------------------------|-----------------|
| Administrador | admin@sga.edu.bo           | Admin123!       |
| Docente       | docente@sga.edu.bo         | Docente123!     |
| Estudiante    | estudiante@sga.edu.bo      | Estudiante123!  |

---

## Funcionalidades implementadas

### RF implementados (según SRS - Actividad 2)
| Código     | Funcionalidad                     | Estado |
|------------|-----------------------------------|--------|
| RF_610.1   | Inicio de sesión con roles        | ✅     |
| RF_620.1   | Registrar estudiante              | ✅     |
| RF_620.2   | Editar información de estudiante  | ✅     |
| RF_620.3   | Eliminar/deshabilitar estudiante  | ✅     |
| RF_630.1   | Gestionar inscripciones           | ✅     |
| RF_640.1   | Registrar calificaciones          | ✅     |
| RF_640.2   | Modificar calificaciones + log    | ✅     |
| RF_650.1   | Consultar historial académico     | ✅     |
| RF_660.1   | Generar reportes / Dashboard      | ✅     |
| RF_670.1   | Gestionar usuarios y roles        | ✅     |

### RNF implementados
| Código     | Requisito                         | Implementación |
|------------|-----------------------------------|----------------|
| RNF_610.1  | Seguridad (BCrypt + roles)        | ✅ |
| RNF_620.1  | Usabilidad                        | ✅ Interfaz intuitiva |
| RNF_640.1  | Disponibilidad 24/7               | ✅ (web app) |
| RNF_650.1  | Integridad de datos + auditoría   | ✅ |
| RNF_670.1  | Compatibilidad navegadores        | ✅ HTML5 estándar |

---

## Arquitectura implementada (3 capas)

```
SGA/
├── Controllers/         ← Capa de Presentación (MVC)
│   ├── BaseController.cs        (autenticación session)
│   ├── AccountController.cs     (login/logout)
│   ├── HomeController.cs        (dashboard)
│   ├── EstudiantesController.cs
│   ├── InscripcionesCalificacionesController.cs
│   └── AdminController.cs
│
├── Services/            ← Capa de Lógica de Negocio
│   └── Services.cs              (AuthService, EstudianteService,
│                                 InscripcionService, CalificacionService)
│
├── Data/                ← Capa de Datos (EF Core)
│   └── SgaDbContext.cs          (modelos + seed inicial)
│
├── Models/              ← Entidades y ViewModels
├── Views/               ← Razor Views (.cshtml)
└── wwwroot/             ← CSS, JS estáticos
```

---

## Estudiantes del grupo

- Soledad Esthefani Peralta Villegas
- Jamyl Zurita Pilinco
- Cristian Eduardo Flores Ponce
- Oscar Denilsón Crespo Carrillo
