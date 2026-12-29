namespace New_ShouhinKanri.Models.ItemImport
{
    // Step 2: SKU詳細設定（商品）
    public class ProductSkuDetailsViewModel
    {
        // T_Import.ImportID of the job shown (from ?importId=); null = no job chosen
        public int? ImportId { get; set; }

        // The job was not found in T_Import (or no importId was given)
        public bool NotFound { get; set; }
        // Header
        public string CatalogNo { get; set; } = "";
        public string BrandCd { get; set; } = "";
        public string BrandName { get; set; } = "";
        public string CapitalCd { get; set; } = "";
        public string CapitalName { get; set; } = "";
        public string CapitalLongName { get; set; } = "";

        // SKU lines
        public List<ProductSkuRow> Rows { get; set; } = new();

        // フラグ choices (従来のフラグ)
        public static readonly IReadOnlyList<KeyValuePair<int, string>> Flags = new List<KeyValuePair<int, string>>
        {
            new(1, "仮JAN"),
            new(2, "仮JAN発行"),
            new(3, "仮JAN取込後"),
            new(4, "自社JAN"),
            new(5, "カタログ掲載なし"),
            new(6, "架空SKU"),
            new(7, "カタログに色サイズ増加"),
            new(8, "追加データ"),
            new(9, "ドロップ"),
            new(10, "販売しない"),
        };

        // JAN codes starting with "2" are temporary (仮JAN)
        public static bool IsTemporaryJan(string? janCd) =>
            !string.IsNullOrEmpty(janCd) && janCd.StartsWith("2");
    }

    public class ProductSkuRow
    {
        public int No { get; set; }
        public int? Flag { get; set; }
        public string BaseAdminCd { get; set; } = "";      // 基本管理コード
        public string SalesAdminCd { get; set; } = "";     // 販売管理コード
        public string CatalogPage { get; set; } = "";      // カタログページ
        public string MakerItem { get; set; } = "";        // メーカー品番
        public string ItemCd { get; set; } = "";           // 社内品番
        public string ItemName { get; set; } = "";         // 商品名
        public string SizeName { get; set; } = "";         // サイズ名 (≦32byte)
        public string ColorName { get; set; } = "";        // カラー名 (≦32byte)
        public string JanCd { get; set; } = "";            // JANCD
        public string SportsCd { get; set; } = "";         // 競技コード
        public string SportsName { get; set; } = "";       // 競技名
        public string SegmentCd { get; set; } = "";        // 分類コード
        public string SegmentName { get; set; } = "";      // 分類名
        public string WebItemName { get; set; } = "";      // Web販売商品名
        public DateOnly? ReleaseDate { get; set; }         // 発売開始日付
        public DateOnly? SalesStartDate { get; set; }      // 販売開始日付
        public string NoticeNo { get; set; } = "";         // 掲示番号
        public DateOnly? NoticeDate { get; set; }          // 掲示日付
        public string RegisteredNote { get; set; } = "";   // 登録済み備考
        public string AddedNote { get; set; } = "";        // 今回追加備考
        public string ChangedNote { get; set; } = "";      // 変更後備考
        public string RegisteredCatalog { get; set; } = "";// 登録済み元カタログ情報
        public string AddedCatalog { get; set; } = "";     // 追加カタログ情報
        public string ChangedCatalog { get; set; } = "";   // 変更後カタログ情報
        public DateOnly? ApprovalDate { get; set; }        // 承認日付
    }
}
