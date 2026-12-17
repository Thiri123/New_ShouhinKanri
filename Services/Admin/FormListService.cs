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

        public FormListService(IFormListRepository repo)
        {
            _repo = repo;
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
                throw new ArgumentException(
                    $"Form ID {m.FormId} already exists. Please enter a different Form ID.");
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
                    $"Form ID {formId} cannot be deleted because it is assigned to users in Form Access.");
            }

            return await _repo.DeleteForm(formId);
        }

        private static void Validate(FormEntryViewModel m)
        {
            if (m.FormId is null or < 1)
            {
                throw new ArgumentException("Form ID must be a number of 1 or more.");
            }

            if (string.IsNullOrWhiteSpace(m.FormName))
            {
                throw new ArgumentException("Form Name is required.");
            }

            if (string.IsNullOrWhiteSpace(m.DisplayName))
            {
                throw new ArgumentException("Display Name is required.");
            }

            if (string.IsNullOrWhiteSpace(m.Path) || !m.Path.Trim().StartsWith('/'))
            {
                throw new ArgumentException("Path must start with \"/\".");
            }
        }
    }
}
