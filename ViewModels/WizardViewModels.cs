using System.ComponentModel.DataAnnotations;

namespace SistemaEscolarWeb.ViewModels;

// =============================================================================
// WIZARD DE CREACIÓN DE USUARIOS · Modelos por paso
// =============================================================================

/// <summary>
/// Estado del wizard que se serializa en TempData entre pasos.
/// Guarda los datos capturados en pasos anteriores.
/// </summary>
public class WizardEstado
{
    // Paso 1
    public string Usuario { get; set; } = "";
    public string Correo { get; set; } = "";
    public bool Activo { get; set; } = true;
    public string OpcionPassword { get; set; } = "default";
    public string? PasswordManual { get; set; }

    // Paso 2
    public int RolId { get; set; }
    public string RolNombre { get; set; } = "";

    // Paso 3 (según rol)
    public int? AlumnoId { get; set; }
    public int? MaestroId { get; set; }
    public List<int> CarrerasIds { get; set; } = new();
}

// -----------------------------------------------------------------------------
// PASO 1: Datos básicos
// -----------------------------------------------------------------------------
public class WizardPaso1ViewModel
{
    [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Entre 3 y 50 caracteres.")]
    [RegularExpression(@"^[a-zA-Z0-9._-]+$",
        ErrorMessage = "Solo letras, números y . _ - (sin espacios).")]
    [Display(Name = "Usuario (login)")]
    public string Usuario { get; set; } = "";

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "Correo inválido.")]
    [StringLength(120)]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = "";

    [Display(Name = "Cuenta activa")]
    public bool Activo { get; set; } = true;

    [Display(Name = "Contraseña temporal")]
    public string OpcionPassword { get; set; } = "default";

    [Display(Name = "Contraseña manual")]
    public string? PasswordManual { get; set; }
}

// -----------------------------------------------------------------------------
// PASO 2: Selección visual de rol
// -----------------------------------------------------------------------------
public class WizardPaso2ViewModel
{
    public List<RolCard> Roles { get; set; } = new();
    public int? RolSeleccionadoId { get; set; }
    public string UsuarioResumen { get; set; } = "";  // para mostrar arriba
}

public class RolCard
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public string Icono { get; set; } = "ti-user";
    public string ColorHex { get; set; } = "#7c3aed";
    public int TotalUsuariosConEsteRol { get; set; }
    public bool RequiereVinculacion { get; set; }  // ALUMNO/DOCENTE/COORDINADOR sí; ADMIN/CAJERO no
}

// -----------------------------------------------------------------------------
// PASO 3: Vinculación (contextual según rol)
// -----------------------------------------------------------------------------
public class WizardPaso3ViewModel
{
    public string TipoVinculacion { get; set; } = "";   // "alumno" | "maestro" | "carrera" | "ninguna"
    public string UsuarioResumen { get; set; } = "";
    public string RolResumen { get; set; } = "";
    public int RolId { get; set; }

    // Galería para ALUMNO
    public List<AlumnoCard> Alumnos { get; set; } = new();
    // Galería para DOCENTE
    public List<MaestroCard> Maestros { get; set; } = new();
    // Galería para COORDINADOR (multi-selección)
    public List<CarreraCard> Carreras { get; set; } = new();

    // Filtros
    public string? Buscar { get; set; }
    public bool SoloSinVincular { get; set; } = true;

    // Selecciones actuales (preservan la elección al recargar)
    public int? AlumnoSeleccionadoId { get; set; }
    public int? MaestroSeleccionadoId { get; set; }
    public List<int> CarrerasSeleccionadasIds { get; set; } = new();
}

public class AlumnoCard
{
    public int Id { get; set; }
    public string Matricula { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string CarreraNombre { get; set; } = "";
    public string? Correo { get; set; }
    public bool YaVinculado { get; set; }
    public string? UsuarioVinculado { get; set; }
    public string Iniciales => NombreCompleto.Length >= 2
        ? string.Concat(NombreCompleto.Split(' ')
            .Where(s => !string.IsNullOrEmpty(s))
            .Take(2)
            .Select(s => s[0]))
            .ToUpper()
        : "??";
}

public class MaestroCard
{
    public int Id { get; set; }
    public string NumeroEmpleado { get; set; } = "";
    public string NombreCompleto { get; set; } = "";
    public string? Correo { get; set; }
    public bool YaVinculado { get; set; }
    public string? UsuarioVinculado { get; set; }
    public string Iniciales => NombreCompleto.Length >= 2
        ? string.Concat(NombreCompleto.Split(' ')
            .Where(s => !string.IsNullOrEmpty(s))
            .Take(2)
            .Select(s => s[0]))
            .ToUpper()
        : "??";
}

public class CarreraCard
{
    public int Id { get; set; }
    public string Clave { get; set; } = "";
    public string Nombre { get; set; } = "";
    public int TotalAlumnos { get; set; }
    public int TotalCoordinadoresActuales { get; set; }
}
