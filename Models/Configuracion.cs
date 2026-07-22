using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Configuracion
{
    public int Id { get; set; }

    public string? Clave { get; set; }

    public string? Valor { get; set; }
}
