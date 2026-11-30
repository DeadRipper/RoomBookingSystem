using System.Security.Cryptography;

namespace RBA.DBase.Security
{
    /// <summary>
    /// Salted PBKDF2 (HMAC-SHA256) password hashing with no external dependencies.
    /// Stored format: "v1.{iterations}.{base64 salt}.{base64 hash}".
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "v1";
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 210_000; // OWASP recommendation for PBKDF2-HMAC-SHA256

        public static string Hash(string password)
        {
            ArgumentException.ThrowIfNullOrEmpty(password);

            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Prefix}.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// Verifies a password against a stored value.
        /// <paramref name="needsRehash"/> is true when the stored value is a legacy plaintext password
        /// (accepted once so existing accounts keep working) or uses outdated parameters;
        /// the caller should then store <see cref="Hash"/> of the password.
        /// </summary>
        public static bool Verify(string password, string stored, out bool needsRehash)
        {
            needsRehash = false;
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored))
                return false;

            if (!TryParse(stored, out var iterations, out var salt, out var expected))
            {
                // Legacy row: password was stored in plaintext before hashing was introduced.
                var match = CryptographicOperations.FixedTimeEquals(
                    System.Text.Encoding.UTF8.GetBytes(password),
                    System.Text.Encoding.UTF8.GetBytes(stored));
                needsRehash = match;
                return match;
            }

            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            var ok = CryptographicOperations.FixedTimeEquals(actual, expected);
            needsRehash = ok && iterations < Iterations;
            return ok;
        }

        private static bool TryParse(string stored, out int iterations, out byte[] salt, out byte[] hash)
        {
            iterations = 0;
            salt = [];
            hash = [];

            var parts = stored.Split('.');
            if (parts.Length != 4 || parts[0] != Prefix || !int.TryParse(parts[1], out iterations) || iterations <= 0)
                return false;

            try
            {
                salt = Convert.FromBase64String(parts[2]);
                hash = Convert.FromBase64String(parts[3]);
                return salt.Length > 0 && hash.Length > 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
