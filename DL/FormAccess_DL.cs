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

        // The Paths (M_Program.Path) of the forms the user can open.
        // Empty when the user does not exist or is deleted.
        Task<List<string>> GetGrantedPaths(string userId);

        // Returns how many forms the user has after saving,
        // or null when the user does not exist (or is deleted)
        Task<int?> SaveFormAccess(string userId, IReadOnlyCollection<int> formIds);

        // User Access popup (Form List): every active user, and whether they have the form
        Task<List<FormUserItem>> GetFormUsers(int formId);

        // User Access popup: the active non-admin users end up with exactly this form setting.
        // Returns how many users have the form after saving, or null when the form does not exist.
        Task<int?> SaveFormUsers(int formId, IReadOnlyCollection<string> userIds);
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
        // PATHS ONE USER CAN OPEN (UserAccessProgram + M_Program)
        // Used by FormAccessChecker (menu + server check). One query.
        // ==================================
        public async Task<List<string>> GetGrantedPaths(string userId)
        {
            return await (
                from a in _context.UserAccessPrograms
                join p in _context.MPrograms on a.FormId equals p.FormId
                where a.UserId == userId
                      && p.Path != null
                      && _context.MUsers.Any(u => u.UserId == userId && u.DeleteDateTime == null)
                select p.Path!)
                .AsNoTracking()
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

        // ==================================
        // USERS OF ONE FORM (User Access popup in Form List)
        // Every active user, with a tick when they have the form. One query.
        // ==================================
        public async Task<List<FormUserItem>> GetFormUsers(int formId)
        {
            return await _context.MUsers
                .AsNoTracking()
                .Where(u => u.DeleteDateTime == null)
                .OrderBy(u => u.UserId)
                .Select(u => new FormUserItem
                {
                    UserId = u.UserId,
                    UserName = u.UserName,
                    Role = u.Role ?? 0,
                    HasAccess = _context.UserAccessPrograms
                        .Any(a => a.UserId == u.UserId && a.FormId == formId)
                })
                .ToListAsync();
        }

        // ==================================
        // SAVE USERS OF ONE FORM: one SQL batch in one transaction.
        // Only the users the popup shows are changed: active users who are not admins.
        // (Admins open every form anyway; deleted users are not shown.)
        //   - unknown, deleted and admin user IDs in the request are ignored
        //   - shown users who are not ticked lose the form
        //   - duplicate rows for the form are deleted
        //   - ticked users who do not have the form yet get it (ID = MAX(ID) + n)
        // ==================================
        public async Task<int?> SaveFormUsers(int formId, IReadOnlyCollection<string> userIds)
        {
            var sql = new StringBuilder("""
                SET NOCOUNT ON;
                SET XACT_ABORT ON;

                IF NOT EXISTS (SELECT 1 FROM M_Program WHERE FormID = @FormId)
                BEGIN
                    SELECT CAST(NULL AS int);
                    RETURN;
                END

                -- The users the popup shows (and may change)
                DECLARE @Shown TABLE (UserID varchar(4) PRIMARY KEY);
                INSERT INTO @Shown (UserID)
                SELECT UserID FROM M_User
                WHERE DeleteDateTime IS NULL AND ISNULL(Role, 0) <> 1;

                DECLARE @Ids TABLE (UserID varchar(4) PRIMARY KEY);

                """);

            var parameters = new List<SqlParameter>
            {
                new("@FormId", SqlDbType.Int) { Value = formId }
            };

            if (userIds.Count > 0)
            {
                // INSERT @Ids SELECT s.UserID FROM @Shown s WHERE s.UserID IN (@U0, @U1, ...)
                var names = new List<string>();
                int i = 0;
                foreach (var userId in userIds)
                {
                    var name = $"@U{i++}";
                    names.Add(name);
                    parameters.Add(new SqlParameter(name, SqlDbType.VarChar, 4) { Value = userId });
                }

                sql.Append("INSERT INTO @Ids (UserID) SELECT s.UserID FROM @Shown s WHERE s.UserID IN (")
                   .Append(string.Join(", ", names))
                   .AppendLine(");");
            }

            sql.Append("""

                BEGIN TRANSACTION;

                -- Shown users who are not ticked
                DELETE FROM UserAccessProgram
                WHERE FormID = @FormId
                  AND UserID IN (SELECT UserID FROM @Shown)
                  AND UserID NOT IN (SELECT UserID FROM @Ids);

                -- Duplicate rows for the same user (keep the first)
                WITH Dup AS (
                    SELECT ROW_NUMBER() OVER (PARTITION BY UserID ORDER BY ID) AS RowNo
                    FROM UserAccessProgram
                    WHERE FormID = @FormId
                )
                DELETE FROM Dup WHERE RowNo > 1;

                -- Newly ticked users
                DECLARE @MaxId int =
                    (SELECT ISNULL(MAX(ID), 0) FROM UserAccessProgram WITH (UPDLOCK, HOLDLOCK));

                INSERT INTO UserAccessProgram (ID, UserID, FormID)
                SELECT @MaxId + ROW_NUMBER() OVER (ORDER BY i.UserID), i.UserID, @FormId
                FROM @Ids i
                WHERE NOT EXISTS (
                    SELECT 1 FROM UserAccessProgram a
                    WHERE a.FormID = @FormId AND a.UserID = i.UserID);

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
