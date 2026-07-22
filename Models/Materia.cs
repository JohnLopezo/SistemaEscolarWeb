using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Materia
{
    public int Id { get; set; }

    public string? Clave { get; set; }

    public string Nombre { get; set; } = null!;

    public int Creditos { get; set; }

    public int Carreraid { get; set; }

    public bool? Activa { get; set; }

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    public virtual Carrera Carrera { get; set; } = null!;

    public virtual ICollection<Horario> Horarios { get; set; } = new List<Horario>();

    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();

    public virtual ICollection<Kardex> Kardices { get; set; } = new List<Kardex>();
}
