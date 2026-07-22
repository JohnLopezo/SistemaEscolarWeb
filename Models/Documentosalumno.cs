using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Documentosalumno
{
    public int Id { get; set; }

    public int? Alumnoid { get; set; }

    public string? Tipo { get; set; }

    public string? Archivo { get; set; }

    public DateTime? Fechacarga { get; set; }

    public virtual Alumno? Alumno { get; set; }
}
