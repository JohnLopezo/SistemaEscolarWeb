using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Bitacoraacceso
{
    public int Id { get; set; }

    public int? Usuarioid { get; set; }

    public DateTime? Fechaacceso { get; set; }

    public string? Ip { get; set; }

    public string? Accion { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
