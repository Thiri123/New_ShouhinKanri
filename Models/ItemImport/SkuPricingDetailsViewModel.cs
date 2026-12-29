namespace New_ShouhinKanri.Models.ItemImport
{
    // Step 3: SKU詳細設定（金額）
    public class SkuPricingDetailsViewModel
    {
        // Header (same as Step 2)
        public string CatalogNo { get; set; } = "";
        public string BrandCd { get; set; } = "";
        public string BrandName { get; set; } = "";
        public string CapitalCd { get; set; } = "";
        public string CapitalName { get; set; } = "";
        public string CapitalLongName { get; set; } = "";

        // Rounding settings (端数処理)
        public int TaxRounding { get; set; } = 1;          // 消費税端数処理
        public int CostRounding { get; set; } = 3;         // 原価端数処理
        public int? TruncateUnit { get; set; }             // 切捨て有無 (空白 / 1 / 2)
        public decimal RoundingExceptionPrice { get; set; } = 300; // 2捨3入7捨8入の例外条件: 税抜定価 ○円以下

        // SKU lines
        public List<SkuPricingRow> Rows { get; set; } = new();

        public int? ImportId { get; set; }

        public bool NotFound { get; set; }

        // 消費税端数処理 / 原価端数処理
        public static readonly IReadOnlyList<KeyValuePair<int, string>> RoundingModes = new List<KeyValuePair<int, string>>
        {
            new(1, "切捨て"),
            new(2, "切上げ"),
            new(3, "四捨五入"),
        };

        // 切捨て有無 (empty key = 1円単位以下)
        public static readonly IReadOnlyList<KeyValuePair<int?, string>> TruncateUnits = new List<KeyValuePair<int?, string>>
        {
            new(null, "1円単位以下"),
            new(1, "10円単位以下"),
            new(2, "100円単位以下"),
        };
    }

    public class SkuPricingRow
    {
        public int No { get; set; }
        public int? Flag { get; set; }
        public string BaseAdminCd { get; set; } = "";      // 基本管理コード
        public string SalesAdminCd { get; set; } = "";     // 販売管理コード
        public string CatalogPage { get; set; } = "";      // カタログページ
        public string MakerItem { get; set; } = "";        // メーカー品番
        public string ItemCd { get; set; } = "";           // 社内品番
        public string ItemName { get; set; } = "";         // 商品名
        public string SizeName { get; set; } = "";         // サイズ名
        public string ColorName { get; set; } = "";        // カラー名

        // 定価
        public decimal? ListPriceWithTax { get; set; }     // 税込定価
        public decimal? ListPrice { get; set; }            // 税抜定価

        // 販売価格
        public decimal? OriginalSalesPrice { get; set; }   // 元販売価格（税込）※3
        public decimal? SalesPrice { get; set; }           // 販売価格（税込）※1
        public decimal? DiscountRate { get; set; }         // 割引率（%）※2
        public int? SalesRounding { get; set; }            // 端数処理
        public decimal? NewSalesPrice { get; set; }        // 変更後販売価格

        // 原価
        public decimal? OriginalCost { get; set; }         // 元原価（税抜）※3
        public decimal? Cost { get; set; }                 // 原価（税抜）※1
        public decimal? CostRateInput { get; set; }        // 原価率（%）※2
        public decimal? NewCost { get; set; }              // 変更後原価

        public string SportsName { get; set; } = "";       // 競技名
        public string SegmentName { get; set; } = "";      // 分類名
        public string Note { get; set; } = "";             // 備考
        public string StaffCd { get; set; } = "";          // 担当者番号

        public string? JanCD { get; set; }

        // ---- Calculated (display only) ----

        // 掛率 = 変更後販売価格 / 税込定価
        public decimal? SalesRate =>
            NewSalesPrice.HasValue && ListPriceWithTax > 0
                ? Math.Round(NewSalesPrice.Value / ListPriceWithTax.Value, 2)
                : null;

        // 変更後販売価格（税抜）, using the ratio of 税抜定価 to 税込定価
        private decimal? NewSalesPriceWithoutTax =>
            NewSalesPrice.HasValue && ListPriceWithTax > 0 && ListPrice.HasValue
                ? Math.Floor(NewSalesPrice.Value * ListPrice.Value / ListPriceWithTax.Value)
                : null;

        // 原価率 = 変更後原価 / 税抜定価
        public decimal? CostRate =>
            NewCost.HasValue && ListPrice > 0
                ? Math.Round(NewCost.Value / ListPrice.Value, 2)
                : null;

        // 粗利額（税抜） = 変更後販売価格（税抜） - 変更後原価
        public decimal? GrossProfit =>
            NewSalesPriceWithoutTax.HasValue && NewCost.HasValue
                ? NewSalesPriceWithoutTax.Value - NewCost.Value
                : null;

        // 粗利率 = 粗利額 / 変更後販売価格（税抜）
        public decimal? GrossProfitRate =>
            GrossProfit.HasValue && NewSalesPriceWithoutTax > 0
                ? Math.Round(GrossProfit.Value / NewSalesPriceWithoutTax.Value, 2)
                : null;
    }
}
