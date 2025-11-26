using System.Security.Cryptography;
using System.Text;
namespace BloodConnectJordan.Security
{
    public sealed class PasswordHasher
    {
        private const int SaltSize = 16; // 128-bit
        private const int HashSize = 32; // SHA256 output size
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.", nameof(password));

            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);
            var hash = ComputeHash(password, salt);
            var result = new byte[SaltSize + HashSize];
            Buffer.BlockCopy(salt, 0, result, 0, SaltSize);
            Buffer.BlockCopy(hash, 0, result, SaltSize, HashSize);
            return Convert.ToBase64String(result);
        }

        public bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;
            byte[] data;
            try
            {
                data = Convert.FromBase64String(storedHash);
            }
            catch
            {
                return false;
            }
            if (data.Length != SaltSize + HashSize) return false;

            var salt = new byte[SaltSize];
            var hash = new byte[HashSize];
            Buffer.BlockCopy(data, 0, salt, 0, SaltSize);
            Buffer.BlockCopy(data, SaltSize, hash, 0, HashSize);
            var computed = ComputeHash(password, salt);
            return CryptographicOperations.FixedTimeEquals(computed, hash);
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            using var sha256 = SHA256.Create();
            var passwordBytes = Encoding.UTF8.GetBytes(password);
            var combined = new byte[salt.Length + passwordBytes.Length];
            Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
            Buffer.BlockCopy(passwordBytes, 0, combined, salt.Length, passwordBytes.Length);
            return sha256.ComputeHash(combined);
        }
    }
}