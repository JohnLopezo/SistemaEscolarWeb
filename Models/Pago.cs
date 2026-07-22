using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Pago
{
    public int Id { get; set; }

    public int? Alumnoid { get; set; }

    public int? Conceptopagoid { get; set; }

    public decimal Monto { get; set; }

    public DateTime? Fechapago { get; set; }

    public string? Referencia { get; set; }

    public string? Observaciones { get; set; }

    public string? Estatus { get; set; }

    public virtual Alumno? Alumno { get; set; }

    public virtual Conceptospago? Conceptopago { get; set; }
}
