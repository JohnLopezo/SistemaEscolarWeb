using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

/// <summary>
/// Catálogo de módulos (secciones) del sistema.
/// Cada fila representa una entrada del menú lateral.
/// </summary>
public partial class Modulo
{
    public int Id { get; set; }

    /// <summary>Texto que se muestra en el menú (ej. "Alumnos", "Calificaciones").</summary>
    public string Nombre { get; set; } = null!;

    /// <summary>Nombre del controlador MVC (ej. "Alumnos", "ConceptosPago").</summary>
    public string Controlador { get; set; } = null!;

    /// <summary>Acción por defecto al que apunta el link (ej. "Index").</summary>
    public string Accion { get; set; } = "Index";

    /// <summary>Clase CSS del ícono de Tabler (ej. "ti-users").</summary>
    public string? Icono { get; set; }

    /// <summary>Categoría del sidebar (ej. "Personas", "Académico", "Finanzas").</summary>
    public string? Categoria { get; set; }

    /// <summary>Orden dentro de su categoría para el sidebar.</summary>
    public int Orden { get; set; }

    /// <summary>Soft delete: false = no aparece en el menú aunque tenga permisos asignados.</summary>
    public bool Activo { get; set; }

    public DateTime Fechacreacion { get; set; }

    // Navegación
    public virtual ICollection<Rolemodulo> Rolemodulos { get; set; } = new List<Rolemodulo>();
}
