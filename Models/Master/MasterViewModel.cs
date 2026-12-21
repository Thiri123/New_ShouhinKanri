namespace New_ShouhinKanri.Models.Master;

// Entry form (the same for every master; labels and lengths come from MasterDefinition)
public class MasterEntry
{
    public string? Code { get; set; }

    public string? Name { get; set; }

    public string? Extra { get; set; }

    public bool IsEdit { get; set; }
}

// A column's size in the database. CountsBytes: varchar (a full-width character takes 2).
public sealed record ColumnLimit(int MaxLength, bool CountsBytes);

// One row of the list
public class MasterRow
{
    public string Code { get; set; } = "";

    public string? Name { get; set; }

    public string? Extra { get; set; }

    public DateTime? CreatedDateTime { get; set; }

    public DateTime? UpdatedDateTime { get; set; }

    public DateTime? LastChanged => UpdatedDateTime ?? CreatedDateTime;
}

// One page of search results
public class MasterPageResult
{
    public List<MasterRow> Rows { get; set; } = new();

    public int TotalCount { get; set; }

    public int Page { get; set; } = 1;
}

// Whole master page: entry form + search + list
public class MasterPageViewModel
{
    public required MasterDefinition Definition { get; init; }

    public MasterEntry Entry { get; set; } = new();

    // Column sizes in the database, for the text boxes (maxlength / data-max-bytes)
    public ColumnLimit? CodeColumn { get; set; }
    public ColumnLimit? NameColumn { get; set; }
    public ColumnLimit? ExtraColumn { get; set; }

    public List<MasterRow> Rows { get; set; } = new();

    public string? Search { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalCount { get; set; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));

    public int FirstItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;

    public int LastItem => Math.Min(Page * PageSize, TotalCount);

    // Page links to show: 1 … 4 5 [6] 7 8 … 20   (0 = "…")
    public IEnumerable<int> PageLinks()
    {
        int last = TotalPages;
        int from = Math.Max(1, Page - 2);
        int to = Math.Min(last, Page + 2);

        if (from > 1) yield return 1;
        if (from > 2) yield return 0;

        for (int p = from; p <= to; p++) yield return p;

        if (to < last - 1) yield return 0;
        if (to < last) yield return last;
    }
}
