using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Conceptospago
{
    public int Id { get; set; }

    public string Clave { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal? Montobase { get; set; }

    public bool? Activo { get; set; }

    public DateTime? Fechacreacion { get; set; }

    public virtual ICollection<Adeudo> Adeudos { get; set; } = new List<Adeudo>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
