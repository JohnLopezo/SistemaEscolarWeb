using System;
using System.Collections.Generic;

namespace SistemaEscolarWeb.Models;

public partial class Alumno
{
    public int Id { get; set; }

    public string Matricula { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Apellidopaterno { get; set; } = null!;

    public string? Apellidomaterno { get; set; }

    public string? Correo { get; set; }

    public string? Telefono { get; set; }

    public DateOnly? Fechanacimiento { get; set; }

    public DateOnly? Fechaalta { get; set; }

    public int Carreraid { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Adeudo> Adeudos { get; set; } = new List<Adeudo>();

    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<Calificacione> Calificaciones { get; set; } = new List<Calificacione>();

    public virtual Carrera Carrera { get; set; } = null!;

    public virtual ICollection<Documentosalumno> Documentosalumnos { get; set; } = new List<Documentosalumno>();

    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();

    public virtual ICollection<Kardex> Kardices { get; set; } = new List<Kardex>();

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();

    public virtual ICollection<Usuarioalumno> Usuarioalumnos { get; set; } = new List<Usuarioalumno>();
}
