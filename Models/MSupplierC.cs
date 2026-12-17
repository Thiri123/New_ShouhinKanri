using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class MSupplierC
{
    public string SupplierCd { get; set; } = null!;

    public string? SupplierName { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? DeletedDateTime { get; set; }
}
