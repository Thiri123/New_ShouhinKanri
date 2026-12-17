using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MSeason
{
    public string SeasonId { get; set; } = null!;

    public string? SeasonName { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? DeletedDateTime { get; set; }
}
