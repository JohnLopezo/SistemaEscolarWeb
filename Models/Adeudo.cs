using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Adeudo
{
    public int Id { get; set; }

    public int? Alumnoid { get; set; }

    public int? Conceptopagoid { get; set; }

    public decimal Monto { get; set; }

    public DateTime? Fechageneracion { get; set; }

    public bool? Pagado { get; set; }

    public virtual Alumno? Alumno { get; set; }

    public virtual Conceptospago? Conceptopago { get; set; }
}
