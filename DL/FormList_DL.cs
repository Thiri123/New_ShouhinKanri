using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using System.Data;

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

        // Deletes the form and its Form Access rows (UserAccessProgram).
        // Returns how many users lost the form, or null when the form does not exist.
        Task<int?> DeleteForm(int formId);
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
        // One SQL batch in one transaction (one round trip to the remote database):
        // the form's Form Access rows (all users, deleted users too) and the form
        // are deleted together, so no access rows are left pointing to a missing form.
        public async Task<int?> DeleteForm(int formId)
        {
            const string sql = """
                SET NOCOUNT ON;
                SET XACT_ABORT ON;

                BEGIN TRANSACTION;

                DECLARE @Users int =
                    (SELECT COUNT(DISTINCT UserID) FROM UserAccessProgram WITH (UPDLOCK, HOLDLOCK)
                     WHERE FormID = @FormId);

                DELETE FROM UserAccessProgram WHERE FormID = @FormId;

                DELETE FROM M_Program WHERE FormID = @FormId;

                IF @@ROWCOUNT = 0
                BEGIN
                    -- No such form: keep everything as it was
                    ROLLBACK TRANSACTION;
                    SELECT CAST(NULL AS int);
                    RETURN;
                END

                COMMIT TRANSACTION;

                SELECT @Users;
                """;

            var connection = (SqlConnection)_context.Database.GetDbConnection();
            bool opened = false;

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
                opened = true;
            }

            try
            {
                await using var command = new SqlCommand(sql, connection);
                command.Parameters.Add(new SqlParameter("@FormId", SqlDbType.Int) { Value = formId });

                var result = await command.ExecuteScalarAsync();

                return result is int users ? users : null;
            }
            finally
            {
                if (opened)
                {
                    await connection.CloseAsync();
                }
            }
        }
    }
}
