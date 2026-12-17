using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Admin;
using System.Text.RegularExpressions;

namespace New_ShouhinKanri.Services.Admin
{
    public interface IFormAccessService
    {
        Task<List<FormAccessItem>> GetForms();

        Task<List<int>> GetGrantedFormIds(string userId);

        Task<int> SaveFormAccess(string userId, IEnumerable<int>? formIds);
    }

    public class FormAccessService : IFormAccessService
    {
        private readonly IFormAccessRepository _repo;

        public FormAccessService(IFormAccessRepository repo)
        {
            _repo = repo;
        }

        // ==================================
        // ALL FORMS (names for the popup)
        // ==================================
        public Task<List<FormAccessItem>> GetForms() => _repo.GetForms();

        // ==================================
        // FORMS ONE USER CAN OPEN
        // ==================================
        public async Task<List<int>> GetGrantedFormIds(string userId)
        {
            CheckUserId(userId);
            return await _repo.GetGrantedFormIds(userId);
        }

        // ==================================
        // SAVE FORM ACCESS FOR ONE USER
        // ==================================
        public async Task<int> SaveFormAccess(string userId, IEnumerable<int>? formIds)
        {
            CheckUserId(userId);

            var ids = (formIds ?? Enumerable.Empty<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();

            if (ids.Count > 1000)
            {
                throw new ArgumentException("Too many forms selected.");
            }

            return await _repo.SaveFormAccess(userId, ids)
                ?? throw new KeyNotFoundException($"User {userId} was not found.");
        }

        private static void CheckUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                !Regex.IsMatch(userId, @"^[A-Za-z0-9]{4}$"))
            {
                throw new ArgumentException(
                    "User ID must contain exactly 4 letters or numbers.");
            }
        }
    }
}
