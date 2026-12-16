
using Microsoft.AspNetCore.Identity;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Admin;

namespace New_ShouhinKanri.Services.Admin
{
    public interface IUserManagementService
    {
        Task<List<UserListModel>> GetUserList();

        Task<bool> M_User_Insert(UserEntryViewModel m);

        Task<bool> UpdateUser(UserEntryViewModel m);

        Task<bool> DeleteUser(string id);
    }

    public class UserManagementService : IUserManagementService
    {
        private readonly IUserEntryRepository _repo;

        private readonly IPasswordHasher<UserEntryViewModel>
            _passwordHasher;

        public UserManagementService(
            IUserEntryRepository repo,
            IPasswordHasher<UserEntryViewModel> passwordHasher)
        {
            _repo = repo;
            _passwordHasher = passwordHasher;
        }

        // ==================================
        // GET USER LIST
        // ==================================
        public async Task<List<UserListModel>> GetUserList()
        {
            return await _repo.GetUserList();
        }

        // ==================================
        // INSERT USER
        // ==================================
        public async Task<bool> M_User_Insert(UserEntryViewModel m)
        {
            if (string.IsNullOrWhiteSpace(m.UserName))
            {
                throw new ArgumentException(
                    "User Name is required.");
            }

            if (string.IsNullOrWhiteSpace(m.Password))
            {
                throw new ArgumentException(
                    "Password is required.");
            }

            if (m.Role != UserRoles.User &&
                m.Role != UserRoles.Admin)
            {
                throw new ArgumentException(
                    "Invalid user role.");
            }

            string userName = m.UserName.Trim();

            // Hash password before database insertion
            string hashedPassword =
                _passwordHasher.HashPassword(
                    m, m.Password);

            // Call DL
            return await _repo.M_User_Insert(
                m.UserId!,
                userName,
                hashedPassword,
                m.Role,
                null);

            //return newUserId;
        }

        public async Task<bool> UpdateUser(UserEntryViewModel m)
        {
            // Validate UserID
            if (string.IsNullOrWhiteSpace(m.UserId) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    m.UserId, @"^[A-Za-z0-9]{4}$"))
            {
                throw new ArgumentException(
                    "User ID must be exactly 4 characters and contain only letters or numbers.");
            }

            // Validate UserName
            if (string.IsNullOrWhiteSpace(m.UserName))
            {
                throw new ArgumentException("User Name is required.");
            }

            // Validate Role
            if (m.Role != UserRoles.User &&
                m.Role != UserRoles.Admin)
            {
                throw new ArgumentException("Invalid Role.");
            }

            string? hashedPassword = null;

            // Hash password only when a new password is entered
            if (!string.IsNullOrWhiteSpace(m.Password))
            {
                hashedPassword = _passwordHasher.HashPassword(
                    m, m.Password);
            }

            return await _repo.UpdateUser(
                m.UserId,
                m.UserName.Trim(),
                hashedPassword,
                m.Role);
        }
        // ==================================
        // DELETE USER
        // ==================================
        public async Task<bool> DeleteUser(string id)
        {
            return await _repo.DeleteUser(id);
        }
    }
}
