using System;
using System.Security.Cryptography;
using System.Text;

namespace EquipTrack.Services
{
    /// <summary>PBKDF2-SHA256, 100000 iterations, 16-byte salt, 32-byte hash, both Base64.</summary>
    public static class PasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltBytes = 16;
        private const int HashBytes = 32;

        public static string Hash(string password, out string salt)
        {
            var saltBytes = new byte[SaltBytes];
            using (RandomNumberGenerator random = RandomNumberGenerator.Create())
                random.GetBytes(saltBytes);
            salt = Convert.ToBase64String(saltBytes);
            return Convert.ToBase64String(Derive(password, saltBytes));
        }

        public static bool Verify(string password, string hash, string salt)
        {
            if (password == null || string.IsNullOrEmpty(hash) || string.IsNullOrEmpty(salt))
                return false;
            try
            {
                return CryptographicOperations.FixedTimeEquals(
                    Derive(password, Convert.FromBase64String(salt)), Convert.FromBase64String(hash));
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] Derive(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(password ?? string.Empty), salt,
                Iterations, HashAlgorithmName.SHA256, HashBytes);
        }
    }
}
