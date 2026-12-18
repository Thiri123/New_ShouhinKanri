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
