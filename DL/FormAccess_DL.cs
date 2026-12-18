using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models.Admin;
using System.Data;
using System.Text;

namespace New_ShouhinKanri.DL
{
    // UserAccessProgram: links M_User (UserID) and M_Program (FormID)
    //
    // The database is on a remote server (~150-300 ms per round trip),
    // so every method here is ONE round trip.
    public interface IFormAccessRepository
    {
        Task<List<FormAccessItem>> GetForms();

        Task<List<int>> GetGrantedFormIds(string userId);

        // Returns how many forms the user has after saving,
        // or null when the user does not exist (or is deleted)
        Task<int?> SaveFormAccess(string userId, IReadOnlyCollection<int> formIds);
    }

    public class FormAccess_DL : IFormAccessRepository
    {
        private readonly ShouhinKanriDbContext _context;

        public FormAccess_DL(ShouhinKanriDbContext context)
        {
            _context = context;
        }

        // ==================================
        // ALL FORMS (M_Program)
        // ==================================
        public async Task<List<FormAccessItem>> GetForms()
        {
            return await _context.MPrograms
                .AsNoTracking()
                .OrderBy(f => f.FormId)
                .Select(f => new FormAccessItem
                {
                    FormId = f.FormId,
                    FormName = f.FormName,
                    DisplayName = f.DisplayName
                })
                .ToListAsync();
        }

        // ==================================
        // FORMS ONE USER CAN OPEN (UserAccessProgram)
        // ==================================
        public async Task<List<int>> GetGrantedFormIds(string userId)
        {
            return await _context.UserAccessPrograms
                .AsNoTracking()
                .Where(a => a.UserId == userId && a.FormId != null)
                .Select(a => a.FormId!.Value)
                .Distinct()
                .ToListAsync();
        }

        // ==================================
        // SAVE: the user ends up with exactly these forms.
        // One SQL batch in one transaction:
        //   - unknown Form IDs (not in M_Program) are ignored
        //   - rows for unticked forms and duplicate rows are deleted
        //   - rows for newly ticked forms are added (ID = MAX(ID) + n,
        //     because ID is not an identity column; UPDLOCK/HOLDLOCK stops
        //     two saves at the same time from taking the same IDs)
        // ==================================
        public async Task<int?> SaveFormAccess(string userId, IReadOnlyCollection<int> formIds)
        {
            var sql = new StringBuilder("""
                SET NOCOUNT ON;
                SET XACT_ABORT ON;

                IF NOT EXISTS (SELECT 1 FROM M_User WHERE UserID = @UserId AND DeleteDateTime IS NULL)
                BEGIN
                    SELECT CAST(NULL AS int);
                    RETURN;
                END

                DECLARE @Ids TABLE (FormID int PRIMARY KEY);

                """);

            var parameters = new List<SqlParameter>
            {
                new("@UserId", SqlDbType.VarChar, 4) { Value = userId }
            };

            if (formIds.Count > 0)
            {
                // INSERT @Ids SELECT p.FormID FROM M_Program p WHERE p.FormID IN (@F0, @F1, ...)
                var names = new List<string>();
                int i = 0;
                foreach (var formId in formIds)
                {
                    var name = $"@F{i++}";
                    names.Add(name);
                    parameters.Add(new SqlParameter(name, SqlDbType.Int) { Value = formId });
                }

                sql.Append("INSERT INTO @Ids (FormID) SELECT p.FormID FROM M_Program p WHERE p.FormID IN (")
                   .Append(string.Join(", ", names))
                   .AppendLine(");");
            }

            sql.Append("""

                BEGIN TRANSACTION;

                -- Unticked forms
                DELETE FROM UserAccessProgram
                WHERE UserID = @UserId
                  AND (FormID IS NULL OR FormID NOT IN (SELECT FormID FROM @Ids));

                -- Duplicate rows for the same form (keep the first)
                WITH Dup AS (
                    SELECT ROW_NUMBER() OVER (PARTITION BY FormID ORDER BY ID) AS RowNo
                    FROM UserAccessProgram
                    WHERE UserID = @UserId
                )
                DELETE FROM Dup WHERE RowNo > 1;

                -- Newly ticked forms
                DECLARE @MaxId int =
                    (SELECT ISNULL(MAX(ID), 0) FROM UserAccessProgram WITH (UPDLOCK, HOLDLOCK));

                INSERT INTO UserAccessProgram (ID, UserID, FormID)
                SELECT @MaxId + ROW_NUMBER() OVER (ORDER BY i.FormID), @UserId, i.FormID
                FROM @Ids i
                WHERE NOT EXISTS (
                    SELECT 1 FROM UserAccessProgram a
                    WHERE a.UserID = @UserId AND a.FormID = i.FormID);

                COMMIT TRANSACTION;

                SELECT COUNT(*) FROM @Ids;
                """);

            var connection = (SqlConnection)_context.Database.GetDbConnection();
            bool opened = false;

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
                opened = true;
            }

            try
            {
                await using var command = new SqlCommand(sql.ToString(), connection);
                command.Parameters.AddRange(parameters.ToArray());

                var result = await command.ExecuteScalarAsync();

                return result is int count ? count : null;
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
