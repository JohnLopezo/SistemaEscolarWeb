using System;

namespace SistemaEscolarWeb.Models;

/// <summary>
/// Asignación N:N entre usuarios con rol COORDINADOR y las carreras que gestionan.
/// Un coordinador puede tener asignadas una o más carreras.
/// </summary>
public partial class Coordinadorcarrera
{
    public int Id { get; set; }

    public int Usuarioid { get; set; }

    public int Carreraid { get; set; }

    public DateTime Fechaasignacion { get; set; }

    /// <summary>Soft delete: permite quitar la asignación sin borrar el histórico.</summary>
    public bool Activo { get; set; }

    // Navegación
    public virtual Usuario Usuario { get; set; } = null!;
    public virtual Carrera Carrera { get; set; } = null!;
}
