using Microsoft.AspNetCore.Identity;
using New_ShouhinKanri.Models;
namespace New_ShouhinKanri.Services.Auth
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<MUser> _hasher;

        public PasswordService()
        {
            _hasher = new PasswordHasher<MUser>();
        }

        public string HashPassword(MUser user, string password)
        {
            return _hasher.HashPassword(user, password);
        }

        public bool VerifyPassword(
            MUser user,
            string hashedPassword,
            string inputPassword)
        {
            var result = _hasher.VerifyHashedPassword(
                user,
                hashedPassword,
                inputPassword
            );

            return result == PasswordVerificationResult.Success ||
                   result == PasswordVerificationResult.SuccessRehashNeeded;
        }
    }
}
