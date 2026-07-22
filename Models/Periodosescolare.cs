using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Periodosescolare
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public DateOnly? Fechainicio { get; set; }

    public DateOnly? Fechafin { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    public virtual ICollection<Grupoperiodo> Grupoperiodos { get; set; } = new List<Grupoperiodo>();

    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();

    public virtual ICollection<Kardex> Kardices { get; set; } = new List<Kardex>();
}
