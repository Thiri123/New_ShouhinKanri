using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Services.Auth
{
    public interface IPasswordService
    {
        string HashPassword(MUser user, string password);

        bool VerifyPassword(
            MUser user,
            string hashedPassword,
            string inputPassword
        );
    }
}
