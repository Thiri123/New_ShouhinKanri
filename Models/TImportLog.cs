using System;
using System.Collections.Generic;

namespace New_ShouhinKanri.Models;

public partial class TImportLog
{
    public long LogId { get; set; }

    public int ImportId { get; set; }

    public string Action { get; set; } = null!;

    public byte Step { get; set; }

    public byte? ToStep { get; set; }

    public byte Result { get; set; }

    public string UserId { get; set; } = null!;

    public string? FromUserId { get; set; }

    public string? FileName { get; set; }

    public int? FileVersion { get; set; }

    public int? RowCount { get; set; }

    public int? ErrorCount { get; set; }

    public string? Detail { get; set; }

    public DateTime LogDateTime { get; set; }

    public virtual TImport Import { get; set; } = null!;
}
