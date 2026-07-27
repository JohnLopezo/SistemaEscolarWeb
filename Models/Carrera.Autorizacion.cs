using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 2 · Autorización Dinámica
// Extensión de la entidad Carrera con la relación a sus coordinadores asignados.
// =============================================================================
public partial class Carrera
{
    public virtual ICollection<Coordinadorcarrera> Coordinadorcarreras { get; set; } = new List<Coordinadorcarrera>();
}
