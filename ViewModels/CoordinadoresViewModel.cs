using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SistemaEscolarWeb.ViewModels;

// -----------------------------------------------------------------------------
// Vista principal
// -----------------------------------------------------------------------------
public class CoordinadoresListadoViewModel
{
    public List<CoordinadorAsignacion> Asignaciones { get; set; } = new();

    // Filtros
    public bool IncluirInactivas { get; set; }
    public string? BuscarUsuario { get; set; }
    public int? FiltroCarreraId { get; set; }

    // Para el dropdown de filtro por carrera
    public List<SelectListItem> Carreras { get; set; } = new();

    // Contadores
    public int TotalAsignaciones { get; set; }
    public int TotalActivas { get; set; }
    public int TotalCoordinadores { get; set; }
    public int CarrerasSinCoordinador { get; set; }
}

public class CoordinadorAsignacion
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = "";
    public string? UsuarioCorreo { get; set; }
    public bool UsuarioActivo { get; set; }

    public int CarreraId { get; set; }
    public string CarreraNombre { get; set; } = "";
    public string CarreraClave { get; set; } = "";

    public DateTime FechaAsignacion { get; set; }
    public bool Activo { get; set; }

    // Panorama de gestión
    public int TotalAlumnos { get; set; }
    public int TotalMaterias { get; set; }
    public int TotalGrupos { get; set; }
}

// -----------------------------------------------------------------------------
// Formulario de nueva asignación
// -----------------------------------------------------------------------------
public class CoordinadorFormViewModel
{
    [Required(ErrorMessage = "Selecciona un usuario.")]
    [Display(Name = "Usuario coordinador")]
    public int UsuarioId { get; set; }

    [Required(ErrorMessage = "Selecciona una carrera.")]
    [Display(Name = "Carrera")]
    public int CarreraId { get; set; }

    // Selects para el formulario
    public List<SelectListItem> Usuarios { get; set; } = new();
    public List<SelectListItem> Carreras { get; set; } = new();
}
