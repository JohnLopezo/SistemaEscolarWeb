using System;

namespace SistemaEscolarWeb.Models;

// =============================================================================
// Módulo 1 · Seguridad Base
// Extensión de la entidad Usuario. Se mantiene aquí (partial) para NO perder
// las propiedades si en el futuro se regenera el scaffolding con
//    dotnet ef dbcontext scaffold ... --force
// =============================================================================
public partial class Usuario
{
    /// <summary>Contador de intentos fallidos consecutivos. Se reinicia al login exitoso.</summary>
    public int Intentosfallidos { get; set; }

    /// <summary>Fecha/hora hasta la que la cuenta permanece bloqueada. NULL = no bloqueada.</summary>
    public DateTime? Bloqueadohasta { get; set; }

    /// <summary>Timestamp del último login exitoso.</summary>
    public DateTime? Fechaultimoacceso { get; set; }

    /// <summary>Si es TRUE, se redirige al usuario a Cambiar Contraseña tras el login.</summary>
    public bool Debecambiarpassword { get; set; }

    /// <summary>Token temporal para recuperación de contraseña (se usará en Módulo 5).</summary>
    public string? Tokenrecuperacion { get; set; }

    /// <summary>Fecha de expiración del token de recuperación.</summary>
    public DateTime? Tokenexpira { get; set; }
}
