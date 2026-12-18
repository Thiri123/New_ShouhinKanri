
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models.Admin;
using System;
using System.Data;

namespace New_ShouhinKanri.DL
{
    public interface IUserEntryRepository
    {
        Task<List<UserListModel>> GetUserList();

        Task<bool> M_User_Insert(string userId,string userName,string password,int role,int? createdUserId);

        Task<bool> UpdateUser(string userId, string userName,string? password,int role);

        Task<bool> DeleteUser(string id);
    }

    public class UserManagement_DL : IUserEntryRepository
    {
        private readonly IConfiguration _configuration;
        private readonly ShouhinKanriDbContext _context;

        public UserManagement_DL(IConfiguration configuration,ShouhinKanriDbContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        private string ConnectionString =>
            _configuration.GetConnectionString(
                "DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        // ==================================
        // GET USER LIST
        // ==================================
        //public async Task<List<UserListModel>> GetUserList()
        //{
        //    var result = await _context.Set<UserListModel>()
        //       .FromSqlRaw(
        //           "EXEC M_User_Select")
        //       .AsNoTracking()
        //       .ToListAsync();

        //    return result;
        //}
        public async Task<List<UserListModel>> GetUserList()
        {
            var result = new List<UserListModel>();

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("M_User_Select", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    await con.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result.Add(new UserListModel
                            {
                                UserId = reader["UserID"]?.ToString(),

                                UserName = reader["UserName"]?.ToString(),

                                Role = Convert.ToInt32(reader["Role"]),

                                CreatedDateTime =
                                    reader["CreatedDateTime"] == DBNull.Value
                                    ? null
                                    : Convert.ToDateTime(reader["CreatedDateTime"])
                            });
                        }
                    }
                }
            }

            return result;
        }

        // ==================================
        // INSERT USER
        // ==================================
        public async Task<bool> M_User_Insert(
            string userId,
            string userName,
            string password,
            int role,
            int? createdUserId)
        {
            await _context.Database.ExecuteSqlRawAsync(
               "EXEC M_User_Insert " +
               "@UserID={0}, " +
               "@UserName={1}, " +
               "@Password={2}, " +
               "@Role={3}, " +
               "@CreatedUserID={4}",
               userId,
               userName,
               password,
               role,
               createdUserId);
            //return Convert.ToInt32(result);
            return true;
        }
        // ==================================
        // UPDATE USER
        // ==================================
        public async Task<bool> UpdateUser(
            string userId,
            string userName,
            string? password,
            int role)
        {
             await _context.Database.ExecuteSqlRawAsync(
              "EXEC M_User_Update " +
              "@UserId={0},@UserName={1}," +
              "@Password={2},@Role={3}",
              userId,
              userName,
              password,
              role
              );

            return true;
        }
        // ==================================
        // DELETE USER (SOFT DELETE)
        // ==================================
        public async Task<bool> DeleteUser(string id)
        {
            var UserIdParam = new SqlParameter(
                 "@UserId",
                 id
             );

            await _context.Database.ExecuteSqlRawAsync(
                "EXEC M_User_Delete @UserId",
                UserIdParam
            );
            return true;
        }

    }
}
