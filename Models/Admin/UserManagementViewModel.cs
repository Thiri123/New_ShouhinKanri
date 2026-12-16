
using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.Models.Admin;

// Values of M_User.Role
public static class UserRoles
{
    public const int User = 0;
    public const int Admin = 1;

    public static string GetName(int? role) =>
        role == Admin ? "Admin" : "User";
}

// User Entry form
public class UserEntryViewModel
{
    // null or empty = new user, otherwise the user being edited
    public string? UserId { get; set; }

    [Required(ErrorMessage = "User Name is required.")]
    [StringLength(100)]
    [Display(Name = "User Name")]
    public string? UserName { get; set; }

    // Required for a new user; when editing, leave blank to keep the current password
    [StringLength(100)]
    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [Required]
    public int Role { get; set; } = UserRoles.User;

    // Check whether this is an edit operation
    public bool IsEdit => !string.IsNullOrWhiteSpace(UserId);
}

// Whole User Management page: entry form + user list
public class UserManagementViewModel
{
    public UserEntryViewModel Entry { get; set; } = new();

    // UserID shown in the entry form for a new user
    public int NextUserId { get; set; }

    public List<MUser> Users { get; set; } = new();

    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages =>
        Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public int FirstItem =>
        TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;

    public int LastItem =>
        Math.Min(Page * PageSize, TotalCount);
}
