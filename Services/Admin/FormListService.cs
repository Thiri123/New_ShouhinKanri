using Microsoft.Extensions.Localization;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Auth;

namespace New_ShouhinKanri.Services.Admin
{
    public interface IFormListService
    {
        Task<List<MProgram>> GetFormList();

        Task<MProgram?> GetForm(int formId);

        Task<int> GetNextFormId();

        Task<bool> InsertForm(FormEntryViewModel m);

        Task<bool> UpdateForm(FormEntryViewModel m);

        // Returns how many users lost the form, or null when the form does not exist
        Task<int?> DeleteForm(int formId);
    }

    public class FormListService : IFormListService
    {
        private readonly IFormListRepository _repo;
        private readonly IStringLocalizer<SharedResource> _L;
        private readonly IFormAccessChecker _checker;

        public FormListService(IFormListRepository repo, IStringLocalizer<SharedResource> localizer,
                               IFormAccessChecker checker)
        {
            _repo = repo;
            _L = localizer;
            _checker = checker;
        }

        // ==================================
        // GET FORM LIST
        // ==================================
        public Task<List<MProgram>> GetFormList() => _repo.GetFormList();

        public Task<MProgram?> GetForm(int formId) => _repo.GetForm(formId);

        public Task<int> GetNextFormId() => _repo.GetNextFormId();

        // ==================================
        // INSERT FORM
        // ==================================
        public async Task<bool> InsertForm(FormEntryViewModel m)
        {
            Validate(m);

            if (await _repo.GetForm(m.FormId!.Value) != null)
            {
                throw new FieldValidationException(nameof(m.FormId),
                    _L["Form ID {0} already exists. Please enter a different Form ID.", m.FormId].Value);
            }

            var inserted = await _repo.InsertForm(new MProgram
            {
                FormId = m.FormId.Value,
                FormName = m.FormName!.Trim(),
                DisplayName = m.DisplayName!.Trim(),
                Path = m.Path!.Trim(),
                CreatedDateTime = DateTime.Now,
            });

            // Paths are used by the Form Access check: everyone's cached access is reloaded
            _checker.ForgetAll();
            return inserted;
        }

        // ==================================
        // UPDATE FORM
        // ==================================
        public async Task<bool> UpdateForm(FormEntryViewModel m)
        {
            Validate(m);

            var updated = await _repo.UpdateForm(new MProgram
            {
                FormId = m.FormId!.Value,
                FormName = m.FormName!.Trim(),
                DisplayName = m.DisplayName!.Trim(),
                Path = m.Path!.Trim(),
            });

            // The Path may have changed: everyone's cached access is reloaded
            _checker.ForgetAll();
            return updated;
        }

        // ==================================
        // DELETE FORM
        // ==================================
        // The form's Form Access rows are deleted with it (see FormList_DL.DeleteForm)
        public async Task<int?> DeleteForm(int formId)
        {
            var users = await _repo.DeleteForm(formId);

            // Users who had the form lose it from their menu on their next click
            _checker.ForgetAll();
            return users;
        }

        private void Validate(FormEntryViewModel m)
        {
            if (m.FormId is null or < 1 or > 999)
            {
                throw new FieldValidationException(nameof(m.FormId), _L["Form ID must be a number from 1 to 999."].Value);
            }

            if (string.IsNullOrWhiteSpace(m.FormName))
            {
                throw new FieldValidationException(nameof(m.FormName), _L["Form Name is required."].Value);
            }

            if (string.IsNullOrWhiteSpace(m.DisplayName))
            {
                throw new FieldValidationException(nameof(m.DisplayName), _L["Display Name is required."].Value);
            }

            if (string.IsNullOrWhiteSpace(m.Path) || !m.Path.Trim().StartsWith('/'))
            {
                throw new FieldValidationException(nameof(m.Path), _L["Path must start with \"/\"."].Value);
            }

            // Full-width characters take 2 bytes. All three are limited to 100
            // (the columns are varchar(100) / varchar(500), so 100 always fits).
            CheckBytes(nameof(m.FormName), "Form Name", m.FormName, 100);
            CheckBytes(nameof(m.DisplayName), "Display Name", m.DisplayName, 100);
            CheckBytes(nameof(m.Path), "Path", m.Path, 100);
        }

        private void CheckBytes(string field, string label, string? value, int maxBytes)
        {
            if (value != null && DbText.ByteCount(value.Trim()) > maxBytes)
            {
                throw new FieldValidationException(field,
                    _L["{0}: up to {1} half-width characters (full-width counts as 2).", _L[label], maxBytes].Value);
            }
        }
    }
}
