using Microsoft.Extensions.Localization;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Auth;
using System.Text.RegularExpressions;

namespace New_ShouhinKanri.Services.Admin
{
    public interface IFormAccessService
    {
        Task<List<FormAccessItem>> GetForms();

        Task<List<int>> GetGrantedFormIds(string userId);

        Task<int> SaveFormAccess(string userId, IEnumerable<int>? formIds);

        // User Access popup (Form List): one form -> its users
        Task<List<FormUserItem>> GetFormUsers(int formId);

        Task<int> SaveFormUsers(int formId, IEnumerable<string>? userIds);
    }

    public class FormAccessService : IFormAccessService
    {
        private readonly IFormAccessRepository _repo;
        private readonly IStringLocalizer<SharedResource> _L;
        private readonly IFormAccessChecker _checker;

        public FormAccessService(IFormAccessRepository repo, IStringLocalizer<SharedResource> localizer,
                                 IFormAccessChecker checker)
        {
            _repo = repo;
            _L = localizer;
            _checker = checker;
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

            var count = await _repo.SaveFormAccess(userId, ids)
                ?? throw new KeyNotFoundException(_L["User {0} was not found.", userId].Value);

            // The user's menu and page access change on their next click
            _checker.Forget(userId);

            return count;
        }

        // ==================================
        // USERS OF ONE FORM (User Access popup in Form List)
        // ==================================
        public async Task<List<FormUserItem>> GetFormUsers(int formId)
        {
            CheckFormId(formId);
            return await _repo.GetFormUsers(formId);
        }

        // ==================================
        // SAVE USERS OF ONE FORM
        // ==================================
        public async Task<int> SaveFormUsers(int formId, IEnumerable<string>? userIds)
        {
            CheckFormId(formId);

            var ids = (userIds ?? Enumerable.Empty<string>())
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .Select(id => id.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var id in ids)
            {
                CheckUserId(id);
            }

            if (ids.Count > 1000)
            {
                throw new ArgumentException(_L["Too many users selected."].Value);
            }

            var count = await _repo.SaveFormUsers(formId, ids)
                ?? throw new KeyNotFoundException(_L["Form ID {0} was not found.", formId].Value);

            // Many users may have changed: everyone's menu and page access are reloaded
            _checker.ForgetAll();

            return count;
        }

        private void CheckFormId(int formId)
        {
            if (formId < 1)
            {
                throw new ArgumentException(_L["Form ID {0} was not found.", formId].Value);
            }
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
