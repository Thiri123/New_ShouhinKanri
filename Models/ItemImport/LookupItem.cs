namespace New_ShouhinKanri.Models.ItemImport
{
    // One row of the lookup popup (年度 / シーズン / 競技 / 分類): code + name
    public class LookupItem
    {
        public string Code { get; set; } = "";
        public string? Name { get; set; }
    }
}
