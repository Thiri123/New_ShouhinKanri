
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.Admin;

namespace New_ShouhinKanri.Services.Admin
{
    public interface IUserManagementService
    {
        Task<List<MUser>> GetUserList();
        //Task<List<MUser>> AllUserList(string userId);

        Task<bool> M_User_Insert(UserEntryViewModel m);

        Task<bool> UpdateUser(UserEntryViewModel m);

        Task<bool> DeleteUser(string id);
    }

    public class UserManagementService : IUserManagementService
    {
        private readonly IUserEntryRepository _repo;

        private readonly IPasswordHasher<UserEntryViewModel>
            _passwordHasher;

        private readonly IStringLocalizer<SharedResource> _L;

        public UserManagementService(
            IUserEntryRepository repo,
            IPasswordHasher<UserEntryViewModel> passwordHasher,
            IStringLocalizer<SharedResource> localizer)
        {
            _repo = repo;
            _passwordHasher = passwordHasher;
            _L = localizer;
        }

        // ==================================
        // GET USER LIST
        // ==================================
        //public async Task<List<UserListModel>> GetUserList()
        //{
        //    return await _repo.GetUserList();
        //}
        public async Task<List<MUser>> GetUserList()
        {
            return await _repo.GetUserList();
        }
        //public async Task<List<MUser>> AllUserList(string userId)
        //{
        //    return await _repo.AllUserList(userId);
        //}
        // ==================================
        // INSERT USER
        // ==================================
        public async Task<bool> M_User_Insert(UserEntryViewModel m)
        {
            if (string.IsNullOrWhiteSpace(m.UserName))
            {
                throw new ArgumentException(
                    _L["User Name is required."].Value);
            }

            if (string.IsNullOrWhiteSpace(m.Password))
            {
                throw new ArgumentException(
                    _L["Password is required."].Value);
            }

            if (m.Role != UserRoles.User &&
                m.Role != UserRoles.Admin)
            {
                throw new ArgumentException(
                    _L["Invalid user role."].Value);
            }

            string userName = m.UserName.Trim();

            // Hash password before database insertion
            string hashedPassword =
                _passwordHasher.HashPassword(
                    m, m.Password);

            // Call DL
            //return await _repo.M_User_Insert(
            //    m.UserId!,
            //    userName,
            //    hashedPassword,
            //    m.Role,
            //    null);
            var inserted = await _repo.M_User_Insert(new MUser
            {
                UserId = m.UserId,
                UserName = m.UserName!.Trim(),
                Password = hashedPassword,
                Role = m.Role,
                CreatedDateTime = DateTime.UtcNow
            });
            return inserted;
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
                    _L["User ID must be exactly 4 characters and contain only letters or numbers."].Value);
            }

            // Validate UserName
            if (string.IsNullOrWhiteSpace(m.UserName))
            {
                throw new ArgumentException(_L["User Name is required."].Value);
            }

            // Validate Role
            if (m.Role != UserRoles.User &&
                m.Role != UserRoles.Admin)
            {
                throw new ArgumentException(_L["Invalid user role."].Value);
            }

            string? hashedPassword = null;

            // Hash password only when a new password is entered
            if (!string.IsNullOrWhiteSpace(m.Password))
            {
                hashedPassword = _passwordHasher.HashPassword(
                    m, m.Password);
            }
            var updated = await _repo.UpdateUser(new MUser
            {
                UserId = m.UserId,
                UserName = m.UserName!.Trim(),
                Password = hashedPassword,
                Role = m.Role,
                ModifiedDateTime = DateTime.UtcNow,
            });
            return updated;

            //return await _repo.UpdateUser(
            //    m.UserId,
            //    m.UserName.Trim(),
            //    hashedPassword,
            //    m.Role);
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
