using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Asistencia
{
    public int Id { get; set; }

    public int? Alumnoid { get; set; }

    public int? Materiaid { get; set; }

    public DateOnly Fecha { get; set; }

    public bool? Presente { get; set; }

    public virtual Alumno? Alumno { get; set; }

    public virtual Materia? Materia { get; set; }
}
