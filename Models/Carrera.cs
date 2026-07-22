using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Carrera
{
    public int Id { get; set; }

    public string Clave { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool Activa { get; set; }

    public DateTime? Fechacreacion { get; set; }

    public virtual ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();

    public virtual ICollection<Grupo> Grupos { get; set; } = new List<Grupo>();

    public virtual ICollection<Materia> Materia { get; set; } = new List<Materia>();
}
