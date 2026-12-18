namespace New_ShouhinKanri.Models.ItemImport;

// A table on screen, sent by the browser to be returned as an .xlsx file
// (Catalog Item Check: Export button -> POST api/ItemImportApi/ExportExcel)
public sealed class ExcelExportRequest
{
    public string? FileName { get; set; }        // without extension
    public string? SheetName { get; set; }

    public List<string> Headers { get; set; } = new();

    // Indexes of columns written as numbers (e.g. price); every other cell is text,
    // so codes such as "001" keep their leading zeros
    public List<int> NumericColumns { get; set; } = new();

    public List<ExcelExportRow> Rows { get; set; } = new();
}

public sealed class ExcelExportRow
{
    public List<string?> Cells { get; set; } = new();

    // Shown with a red background (e.g. internal item number not found)
    public bool Highlight { get; set; }
}
