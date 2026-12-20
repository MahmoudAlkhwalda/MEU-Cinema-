using System.Security.Cryptography;

namespace MEUCinemaSimple
{
    // We never save the real password. We save: salt + PBKDF2 hash of (password + salt).
    // Saved text looks like:  "salt-in-base64:hash-in-base64"
    internal static class PasswordHelper
    {
        const int Iterations = 100000;   // how many times PBKDF2 repeats (makes guessing slow)
        const int HashSize = 32;         // 32 bytes = 256 bits

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);   // random for every user
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string savedHash)
        {
            string[] parts = savedHash.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

            // Compare in constant time (safer than a normal == loop).
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
