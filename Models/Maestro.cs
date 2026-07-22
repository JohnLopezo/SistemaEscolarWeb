using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Maestro
{
    public int Id { get; set; }

    public string? Numeroempleado { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellidopaterno { get; set; } = null!;

    public string? Apellidomaterno { get; set; }

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public bool? Activo { get; set; }

    public DateOnly? Fechaalta { get; set; }

    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();

    public virtual ICollection<Usuariomaestro> Usuariomaestros { get; set; } = new List<Usuariomaestro>();
}
