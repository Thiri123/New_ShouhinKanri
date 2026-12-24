
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.Admin;
using System;
using System.Data;

namespace New_ShouhinKanri.DL
{
    public interface IUserEntryRepository
    {
        Task<List<MUser>> GetUserList();
        //Task<List<MUser>> AllUserList(string userId);

        //Task<bool> M_User_Insert(string userId,string userName,string password,int role,int? createdUserId);
        Task<bool> M_User_Insert(MUser user);

        Task<bool> UpdateUser(MUser user);

        Task<bool> DeleteUser(string id);
    }

    public class UserManagement_DL : IUserEntryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ShouhinKanriDbContext _context;

        public UserManagement_DL(IConfiguration configuration, ShouhinKanriDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }


        // ==================================
        // GET USER LIST
        // ==================================
        public async Task<List<MUser>> GetUserList()
        {
            return await _context.MUsers
                  .AsNoTracking()
                  .Where(u => u.DeleteDateTime == null)
                  .OrderBy(u => u.UserId)
                  .ToListAsync();
        }
        //public async Task<List<MUser>> AllUserList(string userId)
        //{
        //    return await _context.MUsers
        //   .AsNoTracking()
        //   .Where(u => u.UserId == userId)
        //   .ToListAsync();
        //}
        // ==================================
        // INSERT USER
        // ==================================
        public async Task<bool> M_User_Insert(MUser user)
        {
            _context.MUsers.Add(user);
            return await _context.SaveChangesAsync() > 0;
        }
        //public async Task<bool> M_User_Insert(
        //    string userId,
        //    string userName,
        //    string password,
        //    int role,
        //    int? createdUserId)
        //{
        //    await _context.Database.ExecuteSqlRawAsync(
        //       "EXEC M_User_Insert " +
        //       "@UserID={0}, " +
        //       "@UserName={1}, " +
        //       "@Password={2}, " +
        //       "@Role={3}, " +
        //       "@CreatedUserID={4}",
        //       userId,
        //       userName,
        //       password,
        //       role,
        //       createdUserId);
        //    //return Convert.ToInt32(result);
        //    return true;
        //}
        // ==================================
        // UPDATE USER
        // ==================================
        public async Task<bool> UpdateUser(MUser user)
        {
            var current = await _context.MUsers
               .FirstOrDefaultAsync(f => f.UserId == user.UserId);

            if (current == null)
            {
                return false;
            }

            current.UserName = user.UserName;
            current.Password = user.Password;
            current.Role = user.Role;
            current.ModifiedDateTime = user.ModifiedDateTime;

            await _context.SaveChangesAsync();
            return true;
            // await _context.Database.ExecuteSqlRawAsync(
            //  "EXEC M_User_Update " +
            //  "@UserId={0},@UserName={1}," +
            //  "@Password={2},@Role={3}",
            //  userId,
            //  userName,
            //  password,
            //  role
            //  );

            //return true;
        }
        // ==================================
        // DELETE USER (SOFT DELETE)
        // ==================================
        public async Task<bool> DeleteUser(string id)
        {
            const string sql = """
                 SET NOCOUNT ON;
                 SET XACT_ABORT ON;

                 BEGIN TRANSACTION;

                 DELETE FROM UserAccessProgram
                 WHERE UserID = @UserId;

                 UPDATE M_User
                 SET DeleteDateTime = GETDATE()
                 WHERE UserId = @UserId
                 AND DeleteDateTime IS NULL;

                 IF @@ROWCOUNT = 0
                 BEGIN
                 -- User does not exist
                 ROLLBACK TRANSACTION;
                 SELECT CAST(NULL AS int);
                 RETURN;
                 END

                 COMMIT TRANSACTION;
                """;

            var connection =
                (SqlConnection)_context.Database.GetDbConnection();

            bool opened = false;

            if (connection.State != ConnectionState.Open)
            {
                await connection.OpenAsync();
                opened = true;
            }

            try
            {
                await using var command = new SqlCommand(sql, connection);

                command.Parameters.Add(
                    new SqlParameter("@UserId", SqlDbType.VarChar, 4)
                    {
                        Value = id
                    });

                var result = await command.ExecuteScalarAsync();
                return true;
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
