
using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.Models.Admin;

// Values of M_User.Role
public static class UserRoles
{
    public const int User = 0;
    public const int Admin = 1;

    // Role claim value of an admin, for [Authorize(Roles = UserRoles.AdminRole)] and User.IsInRole(...)
    public const string AdminRole = "1";

    public static string GetName(int? role) =>
        role == Admin ? "Admin" : "User";
}

// User Entry form
public class UserEntryViewModel
{
    [Required(ErrorMessage = "User ID is required.")]
    [RegularExpression(
           @"^[A-Za-z0-9]{4}$",
           ErrorMessage = "User ID must be exactly 4 characters and contain only letters (A-Z) or numbers (0-9).")]
    [Display(Name = "User ID")]
    public string? UserId { get; set; }

    [Required(ErrorMessage = "User Name is required.")]
    [StringLength(200)]
    [Display(Name = "User Name")]
    public string? UserName { get; set; }

    // Required for a new user; when editing, leave blank to keep the current password
    [StringLength(300)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required]
    public int Role { get; set; } = UserRoles.User;

    public bool IsEdit { get; set; }
}

// Whole User Management page: entry form + user list
public class UserManagementViewModel
{
    public UserEntryViewModel Entry { get; set; } = new();
    public List<MUser> Users { get; set; } = new();

    public string NextUserId { get; set; } = string.Empty;

    //public List<UserListModel> Users { get; set; } = new();

    public string? Search { get; set; }

    // List order: Sort = userId | userName | role | created, Dir = asc | desc
    public string Sort { get; set; } = "userId";
    public string Dir { get; set; } = "asc";

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 8;

    public int TotalCount { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }

    public int TotalPages =>
        Math.Max(1, (int)Math.Ceiling(
            TotalCount / (double)PageSize));
}