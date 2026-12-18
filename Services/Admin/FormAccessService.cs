using Microsoft.Extensions.Localization;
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
        private readonly IStringLocalizer<SharedResource> _L;

        public FormAccessService(IFormAccessRepository repo, IStringLocalizer<SharedResource> localizer)
        {
            _repo = repo;
            _L = localizer;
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
                throw new ArgumentException(_L["Too many forms selected."].Value);
            }

            return await _repo.SaveFormAccess(userId, ids)
                ?? throw new KeyNotFoundException(_L["User {0} was not found.", userId].Value);
        }

        private void CheckUserId(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                !Regex.IsMatch(userId, @"^[A-Za-z0-9]{4}$"))
            {
                throw new ArgumentException(
                    _L["User ID must contain exactly 4 letters or numbers."].Value);
            }
        }
    }
}
