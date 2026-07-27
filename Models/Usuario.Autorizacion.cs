using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 2 · Autorización Dinámica
// Nuevas propiedades y navegaciones de la entidad Usuario.
//
// Se mantiene en un archivo separado del scaffolding y del Módulo 1 para que
// cada capa sea claramente identificable.
// =============================================================================
public partial class Usuario
{
    /// <summary>
    /// Marca de seguridad que se recalcula cada vez que cambian los permisos
    /// del usuario o de su rol. Se compara en cada request contra el claim
    /// almacenado en la cookie: si no coincide, se fuerza recarga de claims
    /// (o se cierra la sesión).
    /// </summary>
    public string? Securitystamp { get; set; }

    /// <summary>Carreras que este usuario coordina (aplica solo al rol COORDINADOR).</summary>
    public virtual ICollection<Coordinadorcarrera> Coordinadorcarreras { get; set; } = new List<Coordinadorcarrera>();
}
