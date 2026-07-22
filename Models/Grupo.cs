using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Grupo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public int? Carreraid { get; set; }

    public int Semestre { get; set; }

    public bool? Activo { get; set; }

    public virtual Carrera? Carrera { get; set; }

    public virtual ICollection<Grupoperiodo> Grupoperiodos { get; set; } = new List<Grupoperiodo>();
}
