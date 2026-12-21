namespace New_ShouhinKanri.Models.Admin;

// One form (M_Program) in the Form Access popup
public class FormAccessItem
{
    public int FormId { get; set; }

    public string? FormName { get; set; }

    public string? DisplayName { get; set; }
}

// Sent by the popup's Save button: every form the user should have
public class FormAccessSaveRequest
{
    public List<int> FormIds { get; set; } = new();
}

// One user in the User Access popup (Form List): can this user open the form?
public class FormUserItem
{
    public string UserId { get; set; } = "";

    public string? UserName { get; set; }

    public int Role { get; set; }

    public bool HasAccess { get; set; }
}

// Sent by the User Access popup's Save button: every (non-admin) user who should have the form
public class FormUsersSaveRequest
{
    public List<string> UserIds { get; set; } = new();
}
