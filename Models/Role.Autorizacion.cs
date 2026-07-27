using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 2 · Autorización Dinámica
// Extensión de la entidad Role con la relación a la matriz de permisos.
// =============================================================================
public partial class Role
{
    public virtual ICollection<Rolemodulo> Rolemodulos { get; set; } = new List<Rolemodulo>();
}
