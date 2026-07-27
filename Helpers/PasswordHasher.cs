using BCryptNet = BCrypt.Net.BCrypt;

namespace SistemaEscolarWeb.Helpers

{
    public static class PasswordHasher
    {
        // Balance seguridad / desempeño.
        // 12 rondas ≈ 250-300 ms de CPU por hash en un servidor moderno.
        // Subir a 13 duplica el costo; 11 lo reduce a la mitad.
        private const int WorkFactor = 12;

        /// <summary>Genera un hash BCrypt a partir de una contraseña en claro.</summary>
        public static string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("La contraseña no puede estar vacía.", nameof(password));

            return BCryptNet.HashPassword(password, WorkFactor);
        }

        /// <summary>Verifica una contraseña contra un hash BCrypt. Nunca lanza excepción.</summary>
        public static bool Verify(string password, string? hash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hash))
                return false;

            try
            {
                return BCryptNet.Verify(password, hash);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Hash mal formado: se trata como falla de login sin romper el flujo.
                return false;
            }
        }

        /// <summary>
        /// Indica si un hash existente debe re-generarse porque quedó
        /// con un work factor menor al actual (útil para "upgrade silencioso").
        /// </summary>
        public static bool NecesitaRehash(string? hash)
        {
            if (string.IsNullOrWhiteSpace(hash)) return true;
            try
            {
                return BCryptNet.PasswordNeedsRehash(hash, WorkFactor);
            }
            catch { return true; }
        }
    }
}