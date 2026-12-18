using Microsoft.Extensions.Localization;
using New_ShouhinKanri.DL;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.Admin;

namespace New_ShouhinKanri.Services.Admin
{
    public interface IFormListService
    {
        Task<List<MProgram>> GetFormList();

        Task<MProgram?> GetForm(int formId);

        Task<int> GetNextFormId();

        Task<bool> InsertForm(FormEntryViewModel m);

        Task<bool> UpdateForm(FormEntryViewModel m);

        Task<bool> DeleteForm(int formId);
    }

    public class FormListService : IFormListService
    {
        private readonly IFormListRepository _repo;
        private readonly IStringLocalizer<SharedResource> _L;

        public FormListService(IFormListRepository repo, IStringLocalizer<SharedResource> localizer)
        {
            _repo = repo;
            _L = localizer;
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

            return await _repo.InsertForm(new MProgram
            {
                FormId = m.FormId.Value,
                FormName = m.FormName!.Trim(),
                DisplayName = m.DisplayName!.Trim(),
                Path = m.Path!.Trim(),
                CreatedDateTime = DateTime.Now,
            });
        }

        // ==================================
        // UPDATE FORM
        // ==================================
        public async Task<bool> UpdateForm(FormEntryViewModel m)
        {
            Validate(m);

            return await _repo.UpdateForm(new MProgram
            {
                FormId = m.FormId!.Value,
                FormName = m.FormName!.Trim(),
                DisplayName = m.DisplayName!.Trim(),
                Path = m.Path!.Trim(),
            });
        }

        // ==================================
        // DELETE FORM
        // ==================================
        public async Task<bool> DeleteForm(int formId)
        {
            // Users still have access to this form (UserAccessProgram)
            if (await _repo.IsFormInUse(formId))
            {
                throw new ArgumentException(
                    _L["Form ID {0} cannot be deleted because it is assigned to users in Form Access.", formId].Value);
            }

            return await _repo.DeleteForm(formId);
        }

        private void Validate(FormEntryViewModel m)
        {
            if (m.FormId is null or < 1)
            {
                throw new FieldValidationException(nameof(m.FormId), _L["Form ID must be a number of 1 or more."].Value);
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
        }
    }
}
