using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MYear
{
    public string Id { get; set; } = null!;

    public string Year { get; set; } = null!;

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? DeletedDateTime { get; set; }
}
