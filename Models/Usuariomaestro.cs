using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Usuariomaestro
{
    public int Usuarioid { get; set; }

    public int? Maestroid { get; set; }

    public virtual Maestro? Maestro { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
