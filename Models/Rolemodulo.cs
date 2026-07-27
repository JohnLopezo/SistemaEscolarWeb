using System;

namespace SistemaEscolarWeb.Models;

/// <summary>
/// Matriz de permisos rol × módulo (N:N).
/// Cada fila indica qué operaciones puede hacer un rol sobre un módulo.
/// </summary>
public partial class Rolemodulo
{
    public int Id { get; set; }

    public int Rolid { get; set; }

    public int Moduloid { get; set; }

    /// <summary>¿Aparece en el menú lateral?</summary>
    public bool Puedever { get; set; }

    /// <summary>¿Puede ejecutar acciones de alta (Create)?</summary>
    public bool Puedecrear { get; set; }

    /// <summary>¿Puede ejecutar acciones de edición (Edit)?</summary>
    public bool Puedeeditar { get; set; }

    /// <summary>¿Puede ejecutar acciones de eliminación (Delete)?</summary>
    public bool Puedeeliminar { get; set; }

    public DateTime Fechamodificacion { get; set; }

    // Navegación
    public virtual Role Rol { get; set; } = null!;
    public virtual Modulo Modulo { get; set; } = null!;
}
