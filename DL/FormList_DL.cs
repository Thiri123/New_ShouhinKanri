using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.DL
{
    // M_Program (Form List)
    public interface IFormListRepository
    {
        Task<List<MProgram>> GetFormList();

        Task<MProgram?> GetForm(int formId);

        Task<int> GetNextFormId();

        Task<bool> InsertForm(MProgram form);

        Task<bool> UpdateForm(MProgram form);

        Task<bool> DeleteForm(int formId);

        Task<bool> IsFormInUse(int formId);
    }

    public class FormList_DL : IFormListRepository
    {
        private readonly ShouhinKanriDbContext _context;

        public FormList_DL(ShouhinKanriDbContext context)
        {
            _context = context;
        }

        // ==================================
        // GET FORM LIST
        // ==================================
        public async Task<List<MProgram>> GetFormList()
        {
            return await _context.MPrograms
                .AsNoTracking()
                .OrderBy(f => f.FormId)
                .ToListAsync();
        }

        public async Task<MProgram?> GetForm(int formId)
        {
            return await _context.MPrograms
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.FormId == formId);
        }

        // FormID is not an identity column: suggest the next number
        public async Task<int> GetNextFormId()
        {
            var max = await _context.MPrograms.MaxAsync(f => (int?)f.FormId);
            return (max ?? 0) + 1;
        }

        // ==================================
        // INSERT FORM
        // ==================================
        public async Task<bool> InsertForm(MProgram form)
        {
            _context.MPrograms.Add(form);
            return await _context.SaveChangesAsync() > 0;
        }

        // ==================================
        // UPDATE FORM (CreatedDateTime is kept)
        // ==================================
        public async Task<bool> UpdateForm(MProgram form)
        {
            var current = await _context.MPrograms
                .FirstOrDefaultAsync(f => f.FormId == form.FormId);

            if (current == null)
            {
                return false;
            }

            current.FormName = form.FormName;
            current.DisplayName = form.DisplayName;
            current.Path = form.Path;

            await _context.SaveChangesAsync();
            return true;
        }

        // ==================================
        // DELETE FORM
        // ==================================
        public async Task<bool> DeleteForm(int formId)
        {
            var deleted = await _context.MPrograms
                .Where(f => f.FormId == formId)
                .ExecuteDeleteAsync();

            return deleted > 0;
        }

        // The form is given to a user in UserAccessProgram
        public async Task<bool> IsFormInUse(int formId)
        {
            return await _context.UserAccessPrograms
                .AnyAsync(a => a.FormId == formId);
        }
    }
}
