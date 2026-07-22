using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Grupoperiodo
{
    public int Id { get; set; }

    public int? Grupoid { get; set; }

    public int? Periodoid { get; set; }

    public virtual Grupo? Grupo { get; set; }

    public virtual Periodosescolare? Periodo { get; set; }
}
