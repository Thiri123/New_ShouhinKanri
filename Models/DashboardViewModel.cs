namespace New_ShouhinKanri.Models
{
    // Dashboard: what the user has imported (catalogs / items / SKUs) in a period
    public class DashboardViewModel
    {
        public string Period { get; set; } = "week";  // day | week | month | custom (dates chosen by the user)
        public bool IsCustom => Period == "custom";
        public string PeriodName => Periods.FirstOrDefault(p => p.Key == Period).Value ?? "期間指定";
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }

        // Imports started in the period (newest first)
        public List<ImportHistoryRow> History { get; set; } = new();

        public IEnumerable<ImportHistoryRow> Completed => History.Where(h => h.IsCompleted);

        // Count boxes
        public int CompletedCatalogCount => Completed.Count();
        public int ItemCount => Completed.Sum(h => h.ItemCount);
        public int SkuCount => Completed.Sum(h => h.SkuCount);
        public int InProgressCount => History.Count(h => !h.IsCompleted);

        // Per-day totals of completed imports, newest first (every day of the period, also days with 0)
        public IEnumerable<DailyTotal> Daily
        {
            get
            {
                for (var day = To; day >= From; day = day.AddDays(-1))
                {
                    var rows = Completed.Where(h => DateOnly.FromDateTime(h.ImportedAt) == day).ToList();
                    yield return new DailyTotal(day, rows.Count, rows.Sum(r => r.ItemCount), rows.Sum(r => r.SkuCount));
                }
            }
        }

        public static readonly IReadOnlyList<KeyValuePair<string, string>> Periods = new List<KeyValuePair<string, string>>
        {
            new("day", "今日"),
            new("week", "1週間"),
            new("month", "1ヶ月"),
        };
    }

    public record DailyTotal(DateOnly Date, int CatalogCount, int ItemCount, int SkuCount);

    public class ImportHistoryRow
    {
        public DateTime ImportedAt { get; set; }        // 取込日時
        public string CatalogNo { get; set; } = "";     // カタログ番号
        public string BrandName { get; set; } = "";     // ブランド
        public int ItemCount { get; set; }              // 品番数
        public int SkuCount { get; set; }               // SKU件数
        public int Step { get; set; }                   // 1..4 = 作業中 (current step), 5 = 完了

        public bool IsCompleted => Step >= 5;
    }
}
