using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Horario
{
    public int Id { get; set; }

    public int? Materiaid { get; set; }

    public int? Maestroid { get; set; }

    public string? Diasemana { get; set; }

    public TimeOnly? Horainicio { get; set; }

    public TimeOnly? Horafin { get; set; }

    public int? Aulaid { get; set; }

    public virtual Aula? Aula { get; set; }

    public virtual Maestro? Maestro { get; set; }

    public virtual Materia? Materia { get; set; }
}
