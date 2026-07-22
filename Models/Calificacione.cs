using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Calificacione
{
    public int Id { get; set; }

    public int Alumnoid { get; set; }

    public int Materiaid { get; set; }

    public int Maestroid { get; set; }

    public int Periodoid { get; set; }

    public decimal? Calificacion { get; set; }

    public virtual Alumno Alumno { get; set; } = null!;

    public virtual Maestro Maestro { get; set; } = null!;

    public virtual Materia Materia { get; set; } = null!;

    public virtual Periodosescolare Periodo { get; set; } = null!;
}
