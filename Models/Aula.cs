using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Aula
{
    public int Id { get; set; }

    public string? Clave { get; set; }

    public string? Nombre { get; set; }

    public int? Capacidad { get; set; }

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
