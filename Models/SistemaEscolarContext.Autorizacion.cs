using Microsoft.EntityFrameworkCore;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 2 · Autorización Dinámica
// Registra los DbSets de las 3 tablas nuevas y define su mapeo con Fluent API.
//
// Esta clase partial coexiste con la del Módulo 1 (Seguridad). EF Core invoca
// TODOS los OnModelCreatingPartial encontrados en las partial classes del
// DbContext gracias a la línea "OnModelCreatingPartial(modelBuilder);" que ya
// tienes al final de tu método OnModelCreating.
//
// IMPORTANTE: Como el Módulo 1 ya tiene un archivo con OnModelCreatingPartial,
// aquí usamos un método privado auxiliar que se llama desde una nueva partial
// del método principal. La técnica en .NET 8 para tener varias implementaciones
// del partial es que cada archivo defina UNA sola implementación, y todas las
// implementaciones se concatenen. Sin embargo, C# solo permite UNA implementación
// del partial method por clase. Por eso: aquí NO reimplementamos
// OnModelCreatingPartial, sino que definimos un método estático de configuración
// y lo invocamos desde el partial del Módulo 1.
//
// PARA MANTENER SIMPLICIDAD: dejamos aquí la configuración como método privado
// llamado desde el partial existente. Ver instrucciones en el README.
// =============================================================================
public partial class SistemaEscolarContext
{
    // -------------------------------------------------------------------------
    // DbSets nuevos
    // -------------------------------------------------------------------------
    public virtual DbSet<Modulo> Modulos { get; set; }
    public virtual DbSet<Rolemodulo> Rolemodulos { get; set; }
    public virtual DbSet<Coordinadorcarrera> Coordinadorcarreras { get; set; }

    // -------------------------------------------------------------------------
    // Configuración fluent — se invoca manualmente desde el partial de
    // SistemaEscolarContext.Seguridad.cs (Módulo 1). Ver README.
    // -------------------------------------------------------------------------
    internal static void ConfigurarAutorizacion(ModelBuilder modelBuilder)
    {
        // ---------- Usuario: nueva columna securitystamp ----------
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(e => e.Securitystamp)
                  .HasColumnName("securitystamp")
                  .HasMaxLength(50);
        });

        // ---------- Modulo ----------
        modelBuilder.Entity<Modulo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("modulos_pkey");
            entity.ToTable("modulos");

            entity.HasIndex(e => e.Controlador, "modulos_controlador_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");

            entity.Property(e => e.Nombre)
                  .IsRequired()
                  .HasMaxLength(100)
                  .HasColumnName("nombre");

            entity.Property(e => e.Controlador)
                  .IsRequired()
                  .HasMaxLength(50)
                  .HasColumnName("controlador");

            entity.Property(e => e.Accion)
                  .IsRequired()
                  .HasMaxLength(50)
                  .HasDefaultValue("Index")
                  .HasColumnName("accion");

            entity.Property(e => e.Icono)
                  .HasMaxLength(50)
                  .HasColumnName("icono");

            entity.Property(e => e.Categoria)
                  .HasMaxLength(50)
                  .HasColumnName("categoria");

            entity.Property(e => e.Orden)
                  .HasColumnName("orden")
                  .HasDefaultValue(0);

            entity.Property(e => e.Activo)
                  .HasColumnName("activo")
                  .HasDefaultValue(true);

            entity.Property(e => e.Fechacreacion)
                  .HasColumnName("fechacreacion")
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("(getdate())");
        });

        // ---------- Rolemodulo ----------
        modelBuilder.Entity<Rolemodulo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("rolesmodulos_pkey");
            entity.ToTable("rolesmodulos");

            entity.HasIndex(e => new { e.Rolid, e.Moduloid }, "rolesmodulos_uk").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Rolid).HasColumnName("rolid");
            entity.Property(e => e.Moduloid).HasColumnName("moduloid");

            entity.Property(e => e.Puedever).HasColumnName("puedever").HasDefaultValue(false);
            entity.Property(e => e.Puedecrear).HasColumnName("puedecrear").HasDefaultValue(false);
            entity.Property(e => e.Puedeeditar).HasColumnName("puedeeditar").HasDefaultValue(false);
            entity.Property(e => e.Puedeeliminar).HasColumnName("puedeeliminar").HasDefaultValue(false);

            entity.Property(e => e.Fechamodificacion)
                  .HasColumnName("fechamodificacion")
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Rol)
                  .WithMany(p => p.Rolemodulos)
                  .HasForeignKey(d => d.Rolid)
                  .HasConstraintName("rolesmodulos_rolid_fkey");

            entity.HasOne(d => d.Modulo)
                  .WithMany(p => p.Rolemodulos)
                  .HasForeignKey(d => d.Moduloid)
                  .HasConstraintName("rolesmodulos_moduloid_fkey");
        });

        // ---------- Coordinadorcarrera ----------
        modelBuilder.Entity<Coordinadorcarrera>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("coordinadorescarrera_pkey");
            entity.ToTable("coordinadorescarrera");

            entity.HasIndex(e => new { e.Usuarioid, e.Carreraid }, "coordinadorescarrera_uk").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Usuarioid).HasColumnName("usuarioid");
            entity.Property(e => e.Carreraid).HasColumnName("carreraid");

            entity.Property(e => e.Fechaasignacion)
                  .HasColumnName("fechaasignacion")
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Activo)
                  .HasColumnName("activo")
                  .HasDefaultValue(true);

            entity.HasOne(d => d.Usuario)
                  .WithMany(p => p.Coordinadorcarreras)
                  .HasForeignKey(d => d.Usuarioid)
                  .HasConstraintName("coordinadorescarrera_usuarioid_fkey");

            entity.HasOne(d => d.Carrera)
                  .WithMany(p => p.Coordinadorcarreras)
                  .HasForeignKey(d => d.Carreraid)
                  .HasConstraintName("coordinadorescarrera_carreraid_fkey");
        });
    }
}
