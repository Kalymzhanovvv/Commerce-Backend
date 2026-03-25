using Microsoft.AspNetCore.Identity;

namespace CommerceBackend.Infrastructure.Auth
{
    public class PasswordHash
    {
        private readonly PasswordHasher<object> Hasher = new();

        public string Hash(string password)
        {
            return Hasher.HashPassword(null!, password);
        }

        public PasswordVerificationResult Verify(string hashedPassword, string providedPassword)
        {
            var result = Hasher.VerifyHashedPassword(null!, hashedPassword, providedPassword);
            return result;
        }
    }
}
