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

        // T_Import: every job in progress + the jobs completed in the period
        public List<ImportHistoryRow> History { get; set; } = new();

        public IEnumerable<ImportHistoryRow> Completed => History.Where(h => h.IsCompleted);

        // Count boxes
        public int CompletedCatalogCount => Completed.Count();
        public int ItemCount => Completed.Sum(h => h.ItemCount);
        public int SkuCount => Completed.Sum(h => h.SkuCount);
        public int InProgressCount => History.Count(h => !h.IsCompleted);

        // Per-day totals of completed imports by completion date, newest first (every day of the period, also days with 0)
        public IEnumerable<DailyTotal> Daily
        {
            get
            {
                for (var day = To; day >= From; day = day.AddDays(-1))
                {
                    var rows = Completed.Where(h => h.CountedAt.HasValue && DateOnly.FromDateTime(h.CountedAt.Value) == day).ToList();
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

    // T_Import.Status
    public static class ImportStatus
    {
        public const byte InProgress = 0;   // 作業中
        public const byte Completed = 1;    // 完了
    }

    // T_ImportLog.Result
    public static class LogResult
    {
        public const byte Ok = 0;         // worked
        public const byte Warning = 1;    // worked, some rows have errors
        public const byte Rejected = 9;   // refused, nothing changed
    }

    // One T_ImportLog row in the Dashboard log popup (sent as JSON)
    public class ImportLogRow
    {
        public DateTime LogDateTime { get; set; }
        public string Action { get; set; } = "";        // START / EXPORT / IMPORT / NEXT_STEP / BACK / TAKEOVER / COMPLETE ...
        public byte Step { get; set; }
        public byte? ToStep { get; set; }
        public byte Result { get; set; }                // LogResult
        public string UserName { get; set; } = "";      // M_User.UserName (or the ID)
        public string? FromUserName { get; set; }       // TAKEOVER: previous editor
        public string? FileName { get; set; }
        public int? FileVersion { get; set; }
        public int? RowCount { get; set; }
        public int? ErrorCount { get; set; }
        public string? Detail { get; set; }
    }

    // One T_Import row on the Dashboard
    public class ImportHistoryRow
    {
        public int ImportId { get; set; }               // T_Import.ImportID
        public DateTime? ImportedAt { get; set; }       // 取込日時 (InsertDateTime)
        public DateTime? CompletedAt { get; set; }      // 完了日時 (CompletedDateTime), shown only when it is set

        // Date a completed job is counted on (per-day totals / period / order):
        // CompletedDateTime, or UpdateDateTime / InsertDateTime when it is missing. Never shown.
        public DateTime? CountedAt { get; set; }
        public string CatalogNo { get; set; } = "";     // カタログ番号
        public string BrandName { get; set; } = "";     // ブランド (M_CommonBrand.BrandName)
        public int ItemCount { get; set; }              // 品番数
        public int SkuCount { get; set; }               // SKU件数
        public int Step { get; set; }                   // T_Import.CurrentStep: 1..4
        public byte Status { get; set; }                // T_Import.Status (ImportStatus)
        public string? OperatorId { get; set; }         // 作業者 (user ID)
        public string? OperatorName { get; set; }       // 作業者 (M_User.UserName, or the ID if not found)

        public bool IsCompleted => Status == ImportStatus.Completed;

        // Step for the "In progress StepN" link: always 1..4
        public int SafeStep => Math.Clamp(Step, 1, 4);
    }
}
