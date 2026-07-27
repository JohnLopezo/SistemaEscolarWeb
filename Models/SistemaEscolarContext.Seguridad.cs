using Microsoft.EntityFrameworkCore;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 1 · Seguridad Base
// Configuración fluent de las columnas nuevas agregadas a dbo.usuarios.
// Se implementa via el hook OnModelCreatingPartial que EF Core scaffolding
// invoca automáticamente al final de OnModelCreating.
// -----------------------------------------------------------------------------
// IMPORTANTE:
// Verifica que tu SistemaEscolarContext.cs generado contenga al final del
// método OnModelCreating la línea:
//
//     OnModelCreatingPartial(modelBuilder);
//
// Si NO existe (algunas versiones antiguas del scaffolding la omiten), agrégala
// manualmente al final del método OnModelCreating. Es una llamada segura.
// =============================================================================
public partial class SistemaEscolarContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(e => e.Intentosfallidos)
                  .HasColumnName("intentosfallidos")
                  .HasDefaultValue(0);

            entity.Property(e => e.Bloqueadohasta)
                  .HasColumnName("bloqueadohasta")
                  .HasColumnType("datetime");

            entity.Property(e => e.Fechaultimoacceso)
                  .HasColumnName("fechaultimoacceso")
                  .HasColumnType("datetime");

            entity.Property(e => e.Debecambiarpassword)
                  .HasColumnName("debecambiarpassword")
                  .HasDefaultValue(false);

            entity.Property(e => e.Tokenrecuperacion)
                  .HasColumnName("tokenrecuperacion")
                  .HasMaxLength(200);

            entity.Property(e => e.Tokenexpira)
                  .HasColumnName("tokenexpira")
                  .HasColumnType("datetime");
        });
    }
}
