using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Usuarioalumno
{
    public int Usuarioid { get; set; }

    public int? Alumnoid { get; set; }

    public virtual Alumno? Alumno { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
