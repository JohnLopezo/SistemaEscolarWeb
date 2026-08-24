using Microsoft.EntityFrameworkCore;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 1 · Seguridad Base — ACTUALIZADO en Módulo 2
// -----------------------------------------------------------------------------
// Contiene la implementación única del método partial OnModelCreatingPartial.
// Desde aquí encadenamos las configuraciones de los módulos siguientes.
// =============================================================================
public partial class SistemaEscolarContext
{
    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        // -------------- [MÓDULO 1] Columnas de seguridad en Usuario ----------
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

        // -------------- [MÓDULO 2] Configuración de autorización dinámica ----
        // Registra Modulos, Rolemodulos, Coordinadorcarreras y las nuevas
        // propiedades de Usuario/Role/Carrera.
        ConfigurarAutorizacion(modelBuilder);
    }
}