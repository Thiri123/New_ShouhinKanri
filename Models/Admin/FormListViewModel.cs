using System.ComponentModel.DataAnnotations;

namespace New_ShouhinKanri.Models.Admin;

// Form Entry (one row of M_Program)
public class FormEntryViewModel
{
    [Required(ErrorMessage = "Form ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Form ID must be a number of 1 or more.")]
    [Display(Name = "Form ID")]
    public int? FormId { get; set; }

    [Required(ErrorMessage = "Form Name is required.")]
    [StringLength(100, ErrorMessage = "Form Name must be 100 characters or less.")]
    [Display(Name = "Form Name")]
    public string? FormName { get; set; }

    [Required(ErrorMessage = "Display Name is required.")]
    [StringLength(100, ErrorMessage = "Display Name must be 100 characters or less.")]
    [Display(Name = "Display Name")]
    public string? DisplayName { get; set; }

    [Required(ErrorMessage = "Path is required.")]
    [StringLength(100, ErrorMessage = "Path must be 100 characters or less.")]
    [RegularExpression(@"^/\S*$", ErrorMessage = "Path must start with \"/\" and contain no spaces (e.g. /Admin/FormList).")]
    [Display(Name = "Path")]
    public string? Path { get; set; }

    public bool IsEdit { get; set; }
}

// Whole Form List page: entry form + form list
public class FormListViewModel
{
    public FormEntryViewModel Entry { get; set; } = new();

    public List<MProgram> Forms { get; set; } = new();

    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }
    public int FirstItem { get; set; }
    public int LastItem { get; set; }

    public int TotalPages =>
        Math.Max(1, (int)Math.Ceiling(
            TotalCount / (double)PageSize));
}
