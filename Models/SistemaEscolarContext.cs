using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace SistemaEscolarWeb.Models;

public partial class SistemaEscolarContext : DbContext
{
    public SistemaEscolarContext()
    {
    }

    public SistemaEscolarContext(DbContextOptions<SistemaEscolarContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adeudo> Adeudos { get; set; }

    public virtual DbSet<Alumno> Alumnos { get; set; }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<Aula> Aulas { get; set; }

    public virtual DbSet<Aviso> Avisos { get; set; }

    public virtual DbSet<Bitacoraacceso> Bitacoraaccesos { get; set; }

    public virtual DbSet<Calificacione> Calificaciones { get; set; }

    public virtual DbSet<Carrera> Carreras { get; set; }

    public virtual DbSet<Conceptospago> Conceptospagos { get; set; }

    public virtual DbSet<Configuracion> Configuracions { get; set; }

    public virtual DbSet<Documentosalumno> Documentosalumnos { get; set; }

    public virtual DbSet<Grupo> Grupos { get; set; }

    public virtual DbSet<Grupoperiodo> Grupoperiodos { get; set; }

    public virtual DbSet<Horario> Horarios { get; set; }

    public virtual DbSet<Inscripcione> Inscripciones { get; set; }

    public virtual DbSet<Kardex> Kardices { get; set; }

    public virtual DbSet<Maestro> Maestros { get; set; }

    public virtual DbSet<Materia> Materias { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Periodosescolare> Periodosescolares { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Usuarioalumno> Usuarioalumnos { get; set; }

    public virtual DbSet<Usuariomaestro> Usuariomaestros { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adeudo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("adeudos_pkey");

            entity.ToTable("adeudos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Conceptopagoid).HasColumnName("conceptopagoid");
            entity.Property(e => e.Fechageneracion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechageneracion");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
            entity.Property(e => e.Pagado)
                .HasDefaultValue(false)
                .HasColumnName("pagado");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Adeudos)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("adeudos_alumnoid_fkey");

            entity.HasOne(d => d.Conceptopago).WithMany(p => p.Adeudos)
                .HasForeignKey(d => d.Conceptopagoid)
                .HasConstraintName("adeudos_conceptopagoid_fkey");
        });

        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("alumnos_pkey");

            entity.ToTable("alumnos");

            entity.HasIndex(e => e.Matricula, "alumnos_matricula_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Apellidomaterno)
                .HasMaxLength(100)
                .HasColumnName("apellidomaterno");
            entity.Property(e => e.Apellidopaterno)
                .HasMaxLength(100)
                .HasColumnName("apellidopaterno");
            entity.Property(e => e.Carreraid).HasColumnName("carreraid");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.Fechaalta)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("fechaalta");
            entity.Property(e => e.Fechanacimiento).HasColumnName("fechanacimiento");
            entity.Property(e => e.Matricula)
                .HasMaxLength(20)
                .HasColumnName("matricula");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .HasColumnName("telefono");

            entity.HasOne(d => d.Carrera).WithMany(p => p.Alumnos)
                .HasForeignKey(d => d.Carreraid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("alumnos_carreraid_fkey");
        });

        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("asistencias_pkey");

            entity.ToTable("asistencias");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.Materiaid).HasColumnName("materiaid");
            entity.Property(e => e.Presente)
                .HasDefaultValue(true)
                .HasColumnName("presente");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("asistencias_alumnoid_fkey");

            entity.HasOne(d => d.Materia).WithMany(p => p.Asistencia)
                .HasForeignKey(d => d.Materiaid)
                .HasConstraintName("asistencias_materiaid_fkey");
        });

        modelBuilder.Entity<Aula>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("aulas_pkey");

            entity.ToTable("aulas");

            entity.HasIndex(e => e.Clave, "aulas_clave_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Capacidad).HasColumnName("capacidad");
            entity.Property(e => e.Clave)
                .HasMaxLength(20)
                .HasColumnName("clave");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Aviso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("avisos_pkey");

            entity.ToTable("avisos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Contenido).HasColumnName("contenido");
            entity.Property(e => e.Fechapublicacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechapublicacion");
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .HasColumnName("titulo");
            entity.Property(e => e.Usuarioid).HasColumnName("usuarioid");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Avisos)
                .HasForeignKey(d => d.Usuarioid)
                .HasConstraintName("avisos_usuarioid_fkey");
        });

        modelBuilder.Entity<Bitacoraacceso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("bitacoraaccesos_pkey");

            entity.ToTable("bitacoraaccesos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Accion)
                .HasMaxLength(200)
                .HasColumnName("accion");
            entity.Property(e => e.Fechaacceso)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechaacceso");
            entity.Property(e => e.Ip)
                .HasMaxLength(50)
                .HasColumnName("ip");
            entity.Property(e => e.Usuarioid).HasColumnName("usuarioid");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Bitacoraaccesos)
                .HasForeignKey(d => d.Usuarioid)
                .HasConstraintName("bitacoraaccesos_usuarioid_fkey");
        });

        modelBuilder.Entity<Calificacione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("calificaciones_pkey");

            entity.ToTable("calificaciones");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Calificacion)
                .HasPrecision(5, 2)
                .HasColumnName("calificacion");
            entity.Property(e => e.Maestroid).HasColumnName("maestroid");
            entity.Property(e => e.Materiaid).HasColumnName("materiaid");
            entity.Property(e => e.Periodoid).HasColumnName("periodoid");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Calificaciones)
                .HasForeignKey(d => d.Alumnoid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("calificaciones_alumnoid_fkey");

            entity.HasOne(d => d.Maestro).WithMany(p => p.Calificaciones)
                .HasForeignKey(d => d.Maestroid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("calificaciones_maestroid_fkey");

            entity.HasOne(d => d.Materia).WithMany(p => p.Calificaciones)
                .HasForeignKey(d => d.Materiaid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("calificaciones_materiaid_fkey");

            entity.HasOne(d => d.Periodo).WithMany(p => p.Calificaciones)
                .HasForeignKey(d => d.Periodoid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("calificaciones_periodoid_fkey");
        });

        modelBuilder.Entity<Carrera>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("carreras_pkey");

            entity.ToTable("carreras");

            entity.HasIndex(e => e.Clave, "carreras_clave_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activa)
                .HasDefaultValue(true)
                .HasColumnName("activa");
            entity.Property(e => e.Clave)
                .HasMaxLength(10)
                .HasColumnName("clave");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .HasColumnName("descripcion");
            entity.Property(e => e.Fechacreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechacreacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Conceptospago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("conceptospago_pkey");

            entity.ToTable("conceptospago");

            entity.HasIndex(e => e.Clave, "conceptospago_clave_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Clave)
                .HasMaxLength(20)
                .HasColumnName("clave");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .HasColumnName("descripcion");
            entity.Property(e => e.Fechacreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechacreacion");
            entity.Property(e => e.Montobase)
                .HasPrecision(10, 2)
                .HasColumnName("montobase");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("configuracion_pkey");

            entity.ToTable("configuracion");

            entity.HasIndex(e => e.Clave, "configuracion_clave_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Clave)
                .HasMaxLength(100)
                .HasColumnName("clave");
            entity.Property(e => e.Valor)
                .HasMaxLength(500)
                .HasColumnName("valor");
        });

        modelBuilder.Entity<Documentosalumno>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("documentosalumno_pkey");

            entity.ToTable("documentosalumno");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Archivo)
                .HasMaxLength(500)
                .HasColumnName("archivo");
            entity.Property(e => e.Fechacarga)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechacarga");
            entity.Property(e => e.Tipo)
                .HasMaxLength(100)
                .HasColumnName("tipo");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Documentosalumnos)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("documentosalumno_alumnoid_fkey");
        });

        modelBuilder.Entity<Grupo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("grupos_pkey");

            entity.ToTable("grupos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Carreraid).HasColumnName("carreraid");
            entity.Property(e => e.Nombre)
                .HasMaxLength(20)
                .HasColumnName("nombre");
            entity.Property(e => e.Semestre).HasColumnName("semestre");

            entity.HasOne(d => d.Carrera).WithMany(p => p.Grupos)
                .HasForeignKey(d => d.Carreraid)
                .HasConstraintName("grupos_carreraid_fkey");
        });

        modelBuilder.Entity<Grupoperiodo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("grupoperiodo_pkey");

            entity.ToTable("grupoperiodo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Grupoid).HasColumnName("grupoid");
            entity.Property(e => e.Periodoid).HasColumnName("periodoid");

            entity.HasOne(d => d.Grupo).WithMany(p => p.Grupoperiodos)
                .HasForeignKey(d => d.Grupoid)
                .HasConstraintName("grupoperiodo_grupoid_fkey");

            entity.HasOne(d => d.Periodo).WithMany(p => p.Grupoperiodos)
                .HasForeignKey(d => d.Periodoid)
                .HasConstraintName("grupoperiodo_periodoid_fkey");
        });

        modelBuilder.Entity<Horario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("horarios_pkey");

            entity.ToTable("horarios");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Aulaid).HasColumnName("aulaid");
            entity.Property(e => e.Diasemana)
                .HasMaxLength(20)
                .HasColumnName("diasemana");
            entity.Property(e => e.Horafin).HasColumnName("horafin");
            entity.Property(e => e.Horainicio).HasColumnName("horainicio");
            entity.Property(e => e.Maestroid).HasColumnName("maestroid");
            entity.Property(e => e.Materiaid).HasColumnName("materiaid");

            entity.HasOne(d => d.Aula).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.Aulaid)
                .HasConstraintName("horarios_aulaid_fkey");

            entity.HasOne(d => d.Maestro).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.Maestroid)
                .HasConstraintName("horarios_maestroid_fkey");

            entity.HasOne(d => d.Materia).WithMany(p => p.Horarios)
                .HasForeignKey(d => d.Materiaid)
                .HasConstraintName("horarios_materiaid_fkey");
        });

        modelBuilder.Entity<Inscripcione>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("inscripciones_pkey");

            entity.ToTable("inscripciones");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Fechainscripcion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechainscripcion");
            entity.Property(e => e.Materiaid).HasColumnName("materiaid");
            entity.Property(e => e.Periodoid).HasColumnName("periodoid");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Inscripciones)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("inscripciones_alumnoid_fkey");

            entity.HasOne(d => d.Materia).WithMany(p => p.Inscripciones)
                .HasForeignKey(d => d.Materiaid)
                .HasConstraintName("inscripciones_materiaid_fkey");

            entity.HasOne(d => d.Periodo).WithMany(p => p.Inscripciones)
                .HasForeignKey(d => d.Periodoid)
                .HasConstraintName("inscripciones_periodoid_fkey");
        });

        modelBuilder.Entity<Kardex>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("kardex_pkey");

            entity.ToTable("kardex");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Calificacion)
                .HasPrecision(5, 2)
                .HasColumnName("calificacion");
            entity.Property(e => e.Fecharegistro)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fecharegistro");
            entity.Property(e => e.Materiaid).HasColumnName("materiaid");
            entity.Property(e => e.Periodoid).HasColumnName("periodoid");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Kardices)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("kardex_alumnoid_fkey");

            entity.HasOne(d => d.Materia).WithMany(p => p.Kardices)
                .HasForeignKey(d => d.Materiaid)
                .HasConstraintName("kardex_materiaid_fkey");

            entity.HasOne(d => d.Periodo).WithMany(p => p.Kardices)
                .HasForeignKey(d => d.Periodoid)
                .HasConstraintName("kardex_periodoid_fkey");
        });

        modelBuilder.Entity<Maestro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("maestros_pkey");

            entity.ToTable("maestros");

            entity.HasIndex(e => e.Numeroempleado, "maestros_numeroempleado_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Apellidomaterno)
                .HasMaxLength(100)
                .HasColumnName("apellidomaterno");
            entity.Property(e => e.Apellidopaterno)
                .HasMaxLength(100)
                .HasColumnName("apellidopaterno");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.Fechaalta)
                .HasDefaultValueSql("CURRENT_DATE")
                .HasColumnName("fechaalta");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
            entity.Property(e => e.Numeroempleado)
                .HasMaxLength(20)
                .HasColumnName("numeroempleado");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .HasColumnName("telefono");
        });

        modelBuilder.Entity<Materia>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("materias_pkey");

            entity.ToTable("materias");

            entity.HasIndex(e => e.Clave, "materias_clave_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activa)
                .HasDefaultValue(true)
                .HasColumnName("activa");
            entity.Property(e => e.Carreraid).HasColumnName("carreraid");
            entity.Property(e => e.Clave)
                .HasMaxLength(15)
                .HasColumnName("clave");
            entity.Property(e => e.Creditos).HasColumnName("creditos");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");

            entity.HasOne(d => d.Carrera).WithMany(p => p.Materia)
                .HasForeignKey(d => d.Carreraid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("materias_carreraid_fkey");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pagos_pkey");

            entity.ToTable("pagos");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");
            entity.Property(e => e.Conceptopagoid).HasColumnName("conceptopagoid");
            entity.Property(e => e.Estatus)
                .HasMaxLength(20)
                .HasDefaultValueSql("'PAGADO'::character varying")
                .HasColumnName("estatus");
            entity.Property(e => e.Fechapago)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechapago");
            entity.Property(e => e.Monto)
                .HasPrecision(10, 2)
                .HasColumnName("monto");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(250)
                .HasColumnName("observaciones");
            entity.Property(e => e.Referencia)
                .HasMaxLength(100)
                .HasColumnName("referencia");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("pagos_alumnoid_fkey");

            entity.HasOne(d => d.Conceptopago).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.Conceptopagoid)
                .HasConstraintName("pagos_conceptopagoid_fkey");
        });

        modelBuilder.Entity<Periodosescolare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("periodosescolares_pkey");

            entity.ToTable("periodosescolares");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Fechafin).HasColumnName("fechafin");
            entity.Property(e => e.Fechainicio).HasColumnName("fechainicio");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roles_pkey");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Nombre, "roles_nombre_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(250)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("usuarios_pkey");

            entity.ToTable("usuarios");

            entity.HasIndex(e => e.Usuario1, "usuarios_usuario_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Correo)
                .HasMaxLength(150)
                .HasColumnName("correo");
            entity.Property(e => e.Fechacreacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("fechacreacion");
            entity.Property(e => e.Passwordhash)
                .HasMaxLength(500)
                .HasColumnName("passwordhash");
            entity.Property(e => e.Rolid).HasColumnName("rolid");
            entity.Property(e => e.Usuario1)
                .HasMaxLength(50)
                .HasColumnName("usuario");

            entity.HasOne(d => d.Rol).WithMany(p => p.Usuarios)
                .HasForeignKey(d => d.Rolid)
                .HasConstraintName("usuarios_rolid_fkey");
        });

        modelBuilder.Entity<Usuarioalumno>(entity =>
        {
            entity.HasKey(e => e.Usuarioid).HasName("usuarioalumno_pkey");

            entity.ToTable("usuarioalumno");

            entity.Property(e => e.Usuarioid)
                .ValueGeneratedNever()
                .HasColumnName("usuarioid");
            entity.Property(e => e.Alumnoid).HasColumnName("alumnoid");

            entity.HasOne(d => d.Alumno).WithMany(p => p.Usuarioalumnos)
                .HasForeignKey(d => d.Alumnoid)
                .HasConstraintName("usuarioalumno_alumnoid_fkey");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Usuarioalumno)
                .HasForeignKey<Usuarioalumno>(d => d.Usuarioid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuarioalumno_usuarioid_fkey");
        });

        modelBuilder.Entity<Usuariomaestro>(entity =>
        {
            entity.HasKey(e => e.Usuarioid).HasName("usuariomaestro_pkey");

            entity.ToTable("usuariomaestro");

            entity.Property(e => e.Usuarioid)
                .ValueGeneratedNever()
                .HasColumnName("usuarioid");
            entity.Property(e => e.Maestroid).HasColumnName("maestroid");

            entity.HasOne(d => d.Maestro).WithMany(p => p.Usuariomaestros)
                .HasForeignKey(d => d.Maestroid)
                .HasConstraintName("usuariomaestro_maestroid_fkey");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Usuariomaestro)
                .HasForeignKey<Usuariomaestro>(d => d.Usuarioid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("usuariomaestro_usuarioid_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
