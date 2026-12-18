using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MSegment
{
    public string SegmentCd { get; set; } = null!;

    public string? SegmentName { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? DeletedDateTime { get; set; }
}
