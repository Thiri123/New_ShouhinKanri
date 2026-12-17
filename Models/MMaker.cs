using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MMaker
{
    public string MakerCd { get; set; } = null!;

    public string? MakerName { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? DeletedDateTime { get; set; }
}
