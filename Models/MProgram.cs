using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MProgram
{
    public int FormId { get; set; }

    public string? FormName { get; set; }

    public string? DisplayName { get; set; }

    public string? Path { get; set; }

    public DateTime? CreatedDateTime { get; set; }
}
