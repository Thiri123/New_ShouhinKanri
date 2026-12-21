using New_ShouhinKanri.Data;
using New_ShouhinKanri.DL;

namespace New_ShouhinKanri.Models.Master;

// Describes one master table: which columns are its code and name, their labels
// and lengths, and how rows are deleted. One page per definition (Views/Master/{Key}.cshtml).
public sealed class MasterDefinition
{
    // URL segment, action name and view name: /Master/{Key} -> Views/Master/{Key}.cshtml
    public required string Key { get; init; }

    public required string Title { get; init; }        // "Brand Master"
    public required string ItemName { get; init; }     // "Brand"  ("Brand Entry", "Search brands...")
    public required string Icon { get; init; }         // Bootstrap icon, e.g. "bi-tags"
    public required string TableName { get; init; }    // shown under the title, e.g. "M_CommonBrand"

    // Code (primary key): entered once, read-only when editing
    public required string CodeProperty { get; init; }
    public required string CodeLabel { get; init; }
    public required int CodeMaxLength { get; init; }
    public string? CodePlaceholder { get; init; }

    // Name
    public required string NameProperty { get; init; }
    public required string NameLabel { get; init; }
    public required int NameMaxLength { get; init; }
    public string? NamePlaceholder { get; init; }

    // Optional third column (Brand: BrandPrefix)
    public string? ExtraProperty { get; init; }
    public string? ExtraLabel { get; init; }
    public int ExtraMaxLength { get; init; }
    public string? ExtraPlaceholder { get; init; }

    // true: Delete sets DeletedDateTime and the row is hidden; false: the row is removed
    public bool SoftDelete { get; init; }

    // The table has CreatedDateTime / UpdatedDateTime
    public bool HasTimestamps { get; init; }

    public required Func<ShouhinKanriDbContext, MasterDefinition, IMasterTable> CreateTable { get; init; }

    public bool HasExtra => ExtraProperty != null;
}

public static class MasterDefinitions
{
    public static readonly MasterDefinition Brand = new()
    {
        Key = "Brand",
        Title = "Brand Master",
        ItemName = "Brand",
        Icon = "bi-tags",
        TableName = "M_CommonBrand",
        CodeProperty = nameof(MCommonBrand.BrandCd),
        CodeLabel = "Brand Code",
        CodeMaxLength = 6,
        CodePlaceholder = "Up to 6 characters",
        NameProperty = nameof(MCommonBrand.BrandName),
        NameLabel = "Brand Name",
        NameMaxLength = 40,
        ExtraProperty = nameof(MCommonBrand.BrandPrefix),
        ExtraLabel = "Prefix",
        ExtraMaxLength = 3,
        ExtraPlaceholder = "Up to 3",
        SoftDelete = false,          // M_CommonBrand has no DeletedDateTime
        HasTimestamps = false,
        CreateTable = (db, def) => new MasterTable<MCommonBrand>(db, def),
    };

    public static readonly MasterDefinition Season = new()
    {
        Key = "Season",
        Title = "Season Master",
        ItemName = "Season",
        Icon = "bi-sun",
        TableName = "M_Season",
        CodeProperty = nameof(MSeason.SeasonId),
        CodeLabel = "Season ID",
        CodeMaxLength = 6,
        CodePlaceholder = "Up to 6 characters",
        NameProperty = nameof(MSeason.SeasonName),
        NameLabel = "Season Name",
        NameMaxLength = 100,
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MSeason>(db, def),
    };

    public static readonly MasterDefinition SupplierC = new()
    {
        Key = "SupplierC",
        Title = "Capital Supplier Master",
        ItemName = "Supplier",
        Icon = "bi-building",
        TableName = "M_Supplier_C",
        CodeProperty = nameof(MSupplierC.SupplierCd),
        CodeLabel = "Supplier Code",
        CodeMaxLength = 6,
        CodePlaceholder = "Up to 6 characters",
        NameProperty = nameof(MSupplierC.SupplierName),
        NameLabel = "Supplier Name",
        NameMaxLength = 100,
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MSupplierC>(db, def),
    };

    public static readonly MasterDefinition SupplierT = new()
    {
        Key = "SupplierT",
        Title = "Tennic Supplier Master",
        ItemName = "Supplier",
        Icon = "bi-truck",
        TableName = "M_Supplier_T",
        CodeProperty = nameof(MSupplierT.SupplierCd),
        CodeLabel = "Supplier Code",
        CodeMaxLength = 6,
        CodePlaceholder = "Up to 6 characters",
        NameProperty = nameof(MSupplierT.SupplierName),
        NameLabel = "Supplier Name",
        NameMaxLength = 100,
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MSupplierT>(db, def),
    };

    public static readonly MasterDefinition Year = new()
    {
        Key = "Year",
        Title = "Year Master",
        ItemName = "Year",
        Icon = "bi-calendar3",
        TableName = "M_Year",
        CodeProperty = nameof(MYear.Id),
        CodeLabel = "ID",
        CodeMaxLength = 2,
        CodePlaceholder = "Up to 2",
        NameProperty = nameof(MYear.Year),
        NameLabel = "Year",
        NameMaxLength = 5,
        NamePlaceholder = "e.g. 2026",
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MYear>(db, def),
    };

    public static readonly MasterDefinition Maker = new()
    {
        Key = "Maker",
        Title = "Maker Master",
        ItemName = "Maker",
        Icon = "bi-gear-wide-connected",
        TableName = "M_Maker",
        CodeProperty = nameof(MMaker.MakerCd),
        CodeLabel = "Maker Code",
        CodeMaxLength = 13,
        CodePlaceholder = "Up to 13 characters",
        NameProperty = nameof(MMaker.MakerName),
        NameLabel = "Maker Name",
        NameMaxLength = 50,
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MMaker>(db, def),
    };

    public static readonly MasterDefinition Sport = new()
    {
        Key = "Sport",
        Title = "Sport Master",
        ItemName = "Sport",
        Icon = "bi bi-trophy",
        TableName = "M_Sport",
        CodeProperty = nameof(MSport.SportCd),
        CodeLabel = "Sport Code",
        CodeMaxLength = 6,          // M_Sport.SportCD is varchar(6)
        CodePlaceholder = "Up to 6 characters",
        NameProperty = nameof(MSport.SportName),
        NameLabel = "Sport Name",
        NameMaxLength = 100,
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MSport>(db, def),
    };

    public static readonly MasterDefinition Segment = new()
    {
        Key = "Segment",
        Title = "Segment Master",
        ItemName = "Segment",
        Icon = "bi bi-diagram-3",
        TableName = "M_Segment",
        CodeProperty = nameof(MSegment.SegmentCd),
        CodeLabel = "Segment Code",
        CodeMaxLength = 6,          // M_Segment.SegmentCD is varchar(6)
        CodePlaceholder = "Up to 6 characters",
        NameProperty = nameof(MSegment.SegmentName),
        NameLabel = "Segment Name",
        NameMaxLength = 100,
        SoftDelete = true,
        HasTimestamps = true,
        CreateTable = (db, def) => new MasterTable<MSegment>(db, def),
    };

    // Menu order
    public static readonly IReadOnlyList<MasterDefinition> All =
        new[] { Brand, Season, SupplierC, SupplierT, Year, Maker, Sport, Segment };

    public static MasterDefinition? Find(string? key) =>
        All.FirstOrDefault(d => string.Equals(d.Key, key, StringComparison.OrdinalIgnoreCase));
}
