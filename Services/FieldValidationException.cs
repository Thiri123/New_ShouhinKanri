namespace New_ShouhinKanri.Services;

// Input error that belongs to one field of the entry form.
// The controller shows it under that text box (same as User Management):
//     ModelState.AddModelError("Entry." + ex.Field, ex.Message);
// It is an ArgumentException, so existing catch (ArgumentException) blocks still catch it.
public class FieldValidationException : ArgumentException
{
    // Property name in the entry model, e.g. nameof(FormEntryViewModel.FormId)
    public string Field { get; }

    public FieldValidationException(string field, string message)
        : base(message)
    {
        Field = field;
    }
}
