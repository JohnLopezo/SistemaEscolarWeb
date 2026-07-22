using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Kardex
{
    public int Id { get; set; }

    public int? Alumnoid { get; set; }

    public int? Materiaid { get; set; }

    public decimal? Calificacion { get; set; }

    public int? Periodoid { get; set; }

    public DateTime? Fecharegistro { get; set; }

    public virtual Alumno? Alumno { get; set; }

    public virtual Materia? Materia { get; set; }

    public virtual Periodosescolare? Periodo { get; set; }
}
