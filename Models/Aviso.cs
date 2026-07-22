using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Aviso
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string Contenido { get; set; } = null!;

    public DateTime? Fechapublicacion { get; set; }

    public int? Usuarioid { get; set; }

    public bool? Activo { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
