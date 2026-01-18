using System;
using System.Security.Cryptography;

namespace GymAppBusiness.Security
{
    /// <summary>
    /// PBKDF2 ile güvenli parola hash'leme sınıfı
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;       // 128 bit
        private const int HashSize = 32;       // 256 bit
        private const int Iterations = 100000; // OWASP önerisi

        /// <summary>
        /// Parolayı hash'ler ve salt üretir
        /// </summary>
        public static (string hash, string salt) Hash(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Parola boş olamaz.", nameof(password));

            byte[] saltBytes = RandomNumberGenerator.GetBytes(SaltSize);
            
            using var pbkdf2 = new Rfc2898DeriveBytes(
                password, 
                saltBytes, 
                Iterations, 
                HashAlgorithmName.SHA256);
            
            byte[] hashBytes = pbkdf2.GetBytes(HashSize);

            return (
                Convert.ToBase64String(hashBytes),
                Convert.ToBase64String(saltBytes)
            );
        }

        /// <summary>
        /// Parolayı doğrular (constant-time comparison ile timing attack koruması)
        /// </summary>
        public static bool Verify(string password, string hash, string salt)
        {
            if (string.IsNullOrEmpty(password) || 
                string.IsNullOrEmpty(hash) || 
                string.IsNullOrEmpty(salt))
                return false;

            try
            {
                byte[] saltBytes = Convert.FromBase64String(salt);
                byte[] hashBytes = Convert.FromBase64String(hash);

                using var pbkdf2 = new Rfc2898DeriveBytes(
                    password, 
                    saltBytes, 
                    Iterations, 
                    HashAlgorithmName.SHA256);
                
                byte[] testHash = pbkdf2.GetBytes(HashSize);

                // Constant-time comparison (timing attack koruması)
                return CryptographicOperations.FixedTimeEquals(hashBytes, testHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
