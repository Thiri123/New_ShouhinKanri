using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MSport
{
    public string SportCd { get; set; } = null!;

    public string? SportName { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? DeletedDateTime { get; set; }
}
