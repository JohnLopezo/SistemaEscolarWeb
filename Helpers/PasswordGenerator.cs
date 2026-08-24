using System.Security.Cryptography;
using System.Text;

namespace SistemaEscolarWeb.Helpers;

/// <summary>
/// Genera contraseñas aleatorias que cumplen la política del sistema:
/// mínimo 8 caracteres, con mayúscula, minúscula, número y carácter especial.
/// Usa RandomNumberGenerator (criptográficamente seguro), NO System.Random.
/// </summary>
public static class PasswordGenerator
{
    // Alfabetos por categoría (sin caracteres ambiguos como 0/O, 1/l/I)
    private const string Minusculas = "abcdefghjkmnpqrstuvwxyz";
    private const string Mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
    private const string Numeros    = "23456789";
    private const string Especiales = "!@#$%&*+-=?";

    /// <summary>
    /// Genera una contraseña legible por humanos, de la forma "Xxxx-9999-Yyyy".
    /// Total 14 caracteres agrupados en 3 bloques (más fácil de leer y dictar).
    /// </summary>
    public static string Generar()
    {
        // Bloque 1: 4 letras (1 mayúscula + 3 minúsculas)
        // Bloque 2: 4 números
        // Bloque 3: 3 letras + 1 especial
        var sb = new StringBuilder();

        sb.Append(TomarUno(Mayusculas));
        sb.Append(TomarUno(Minusculas));
        sb.Append(TomarUno(Minusculas));
        sb.Append(TomarUno(Minusculas));
        sb.Append('-');
        for (int i = 0; i < 4; i++) sb.Append(TomarUno(Numeros));
        sb.Append('-');
        sb.Append(TomarUno(Mayusculas));
        sb.Append(TomarUno(Minusculas));
        sb.Append(TomarUno(Minusculas));
        sb.Append(TomarUno(Especiales));

        return sb.ToString();
    }

    private static char TomarUno(string alfabeto)
    {
        var buffer = new byte[4];
        RandomNumberGenerator.Fill(buffer);
        var indice = (int)(BitConverter.ToUInt32(buffer, 0) % (uint)alfabeto.Length);
        return alfabeto[indice];
    }
}
