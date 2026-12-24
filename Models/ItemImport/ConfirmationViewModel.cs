namespace New_ShouhinKanri.Models.ItemImport
{
    // Step 4: 確認 & 登録
    public class ConfirmationViewModel
    {
        // T_Import.ImportID of the job shown (from ?importId=); null = no job chosen
        public int? ImportId { get; set; }

        // The job was not found in T_Import (or no importId was given)
        public bool NotFound { get; set; }

        public string CatalogNo { get; set; } = "";
        public string BrandCd { get; set; } = "";
        public string BrandName { get; set; } = "";

        // One block per item (社内品番), in catalog page order
        public List<ConfirmationItem> Items { get; set; } = new();
    }

    public class ConfirmationItem
    {
        public string CatalogPage { get; set; } = "";   // カタログページ
        public string ItemCd { get; set; } = "";        // 品番（社内品番）
        public string ItemName { get; set; } = "";      // 商品名
        public string BrandName { get; set; } = "";     // ブランド
        public string YearName { get; set; } = "";      // 年度
        public string SeasonName { get; set; } = "";    // シーズン
        public string SportsName { get; set; } = "";    // 競技
        public string SegmentName { get; set; } = "";   // 分類
        public decimal? PriceWithTax { get; set; }      // 税込定価

        // Display order of the matrix; the user can change it by drag and drop
        public List<string> Sizes { get; set; } = new();
        public List<string> Colors { get; set; } = new();

        // JAN code per SKU (size + color)
        public Dictionary<(string Size, string Color), string> Jans { get; set; } = new();

        public string? GetJan(string size, string color) =>
            Jans.TryGetValue((size, color), out var jan) ? jan : null;

        public int SkuCount => Jans.Count;
    }
}
