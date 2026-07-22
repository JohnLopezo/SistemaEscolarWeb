using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string Usuario1 { get; set; } = null!;

    public string Passwordhash { get; set; } = null!;

    public string? Correo { get; set; }

    public bool? Activo { get; set; }

    public DateTime? Fechacreacion { get; set; }

    public int? Rolid { get; set; }

    public virtual ICollection<Aviso> Avisos { get; set; } = new List<Aviso>();

    public virtual ICollection<Bitacoraacceso> Bitacoraaccesos { get; set; } = new List<Bitacoraacceso>();

    public virtual Role? Rol { get; set; }

    public virtual Usuarioalumno? Usuarioalumno { get; set; }

    public virtual Usuariomaestro? Usuariomaestro { get; set; }
}
