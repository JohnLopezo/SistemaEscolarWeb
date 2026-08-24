using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaEscolarWeb.ViewModels;

// -----------------------------------------------------------------------------
// LISTADO
// -----------------------------------------------------------------------------
public class UsuariosListadoViewModel
{
    public List<UsuarioRow> Usuarios { get; set; } = new();

    // Filtros
    public string? Buscar { get; set; }
    public int? RolId { get; set; }
    public string? Estado { get; set; }  // "todos" | "activos" | "inactivos" | "bloqueados"

    // Dropdown de roles para filtro
    public List<SelectListItem> Roles { get; set; } = new();

    // Contadores
    public int TotalUsuarios { get; set; }
    public int TotalActivos { get; set; }
    public int TotalInactivos { get; set; }
    public int TotalBloqueados { get; set; }
}

public class UsuarioRow
{
    public int Id { get; set; }
    public string Usuario { get; set; } = "";
    public string? Correo { get; set; }
    public int? RolId { get; set; }
    public string? RolNombre { get; set; }
    public bool Activo { get; set; }
    public bool EstaBloqueado { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
    public int IntentosFallidos { get; set; }
    public bool DebeCambiarPassword { get; set; }
    public DateTime? FechaUltimoAcceso { get; set; }
    public DateTime FechaCreacion { get; set; }

    /// <summary>Nombre real del alumno o maestro vinculado (si aplica).</summary>
    public string? NombreReal { get; set; }

    /// <summary>True si es el usuario admin (id=1), no se puede eliminar.</summary>
    public bool EsProtegido => Id == 1;
}

// -----------------------------------------------------------------------------
// FORMULARIOS: CREAR y EDITAR
// -----------------------------------------------------------------------------
public class UsuarioFormViewModel
{
    public int Id { get; set; }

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

    [Required(ErrorMessage = "Selecciona un rol.")]
    [Display(Name = "Rol del usuario")]
    public int RolId { get; set; }

    [Display(Name = "Cuenta activa")]
    public bool Activo { get; set; } = true;

    // Solo para CREAR — decisión de contraseña
    [Display(Name = "Contraseña temporal")]
    public string OpcionPassword { get; set; } = "default"; // "default" | "generada" | "manual"

    [Display(Name = "Contraseña manual")]
    public string? PasswordManual { get; set; }

    // Para el dropdown de roles
    public List<SelectListItem> Roles { get; set; } = new();
}

// -----------------------------------------------------------------------------
// RESULTADO DE CREACIÓN (para mostrar la contraseña temporal una sola vez)
// -----------------------------------------------------------------------------
public class UsuarioCreadoViewModel
{
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = "";
    public string PasswordTemporal { get; set; } = "";
}

// -----------------------------------------------------------------------------
// RESETEO DE CONTRASEÑA
// -----------------------------------------------------------------------------
public class ResetPasswordViewModel
{
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = "";

    /// <summary>"default" | "generada" | "manual"</summary>
    public string OpcionPassword { get; set; } = "default";

    [Display(Name = "Contraseña manual")]
    public string? PasswordManual { get; set; }
}

public class ResetPasswordResultadoViewModel
{
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = "";
    public string PasswordNueva { get; set; } = "";
}

// -----------------------------------------------------------------------------
// BITÁCORA DE UN USUARIO
// -----------------------------------------------------------------------------
public class BitacoraUsuarioViewModel
{
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = "";
    public List<BitacoraEntry> Registros { get; set; } = new();
    public int TotalRegistros { get; set; }
}

public class BitacoraEntry
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string? Ip { get; set; }
    public string Accion { get; set; } = "";
}
