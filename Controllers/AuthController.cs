using System.Security.Cryptography;

namespace WarnetManagement.Api.Services
{
    public static class PasswordHasher
    {
        private const int DefaultIterations = 210000;
        private const int SaltSize = 16;
        private const int KeySize = 32;

        // Membuat password hash
        public static string Hash(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Password tidak boleh kosong."
                );
            }

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                DefaultIterations,
                HashAlgorithmName.SHA256,
                KeySize
            );

            return $"PBKDF2-SHA256${DefaultIterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        // Memeriksa password dengan hash di database
        public static bool Verify(
            string password,
            string encodedHash)
        {
            if (string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(encodedHash))
            {
                return false;
            }

            try
            {
                string[] parts = encodedHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "PBKDF2-SHA256")
                {
                    return false;
                }

                if (!int.TryParse(parts[1], out int iterations) ||
                    iterations < 10000 ||
                    iterations > 2000000)
                {
                    return false;
                }

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length
                );

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash
                );
            }
            catch (FormatException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}

// Authentication controller placeholder.
