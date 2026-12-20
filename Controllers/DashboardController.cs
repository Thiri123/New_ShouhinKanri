using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Models;
using Microsoft.AspNetCore.Authorization;
using New_ShouhinKanri.Filters;
namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    // Every logged-in user can open the Dashboard (it is not a form in Form Access)
    [SkipFormAccess]
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        
        public DashboardController(ILogger<DashboardController> logger)
        {
            _logger = logger;
        }

        // period: day (今日) | week (1週間) | month (1ヶ月)
        // or a date range chosen by the user: from / to (period = custom)
        public IActionResult Index(string? period, DateOnly? from, DateOnly? to)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            if (from.HasValue || to.HasValue)
            {
                period = "custom";
                // Only one date given: use it for both ends
                var start = from ?? to!.Value;
                var end = to ?? from!.Value;
                // Dates entered the wrong way round
                if (start > end) (start, end) = (end, start);
                // Keep the per-day list a sensible length
                if (end.DayNumber - start.DayNumber > MaxRangeDays) start = end.AddDays(-MaxRangeDays);
                from = start;
                to = end;
            }
            else
            {
                period = period is "day" or "week" or "month" ? period : "week";
                to = today;
                from = period switch
                {
                    "day" => today,
                    "month" => today.AddMonths(-1).AddDays(1),
                    _ => today.AddDays(-6),
                };
            }

            return View(BuildModel(period, from.Value, to.Value));
        }

        // Longest range for the date filter (about one year)
        private const int MaxRangeDays = 366;

        private static DashboardViewModel BuildModel(string period, DateOnly from, DateOnly to)
        {
            return new DashboardViewModel
            {
                Period = period,
                From = from,
                To = to,
                // TODO: load the user's import history from the database
                History = BuildSampleHistory()
                    .Where(h => DateOnly.FromDateTime(h.ImportedAt) >= from && DateOnly.FromDateTime(h.ImportedAt) <= to)
                    .OrderByDescending(h => h.ImportedAt)
                    .ToList(),
            };
        }

        // Open without login, so errors before login can still be shown
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // =====================================================
        // DESIGN SAMPLE DATA (last 31 days, same every time)
        // TODO: remove when the history is loaded from the database.
        // =====================================================
        private static List<ImportHistoryRow> BuildSampleHistory()
        {
            var random = new Random(42);
            var brands = new[] { "ローチェ", "ミズノ", "ヨネックス", "アシックス", "プーマ" };
            var today = DateTime.Today;
            var rows = new List<ImportHistoryRow>();
            var catalogNo = 1;

            for (var daysAgo = 30; daysAgo >= 0; daysAgo--)
            {
                var day = today.AddDays(-daysAgo);
                if (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday) continue;

                var count = random.Next(0, 4);
                for (var n = 0; n < count; n++)
                {
                    var items = random.Next(2, 12);
                    rows.Add(new ImportHistoryRow
                    {
                        ImportedAt = day.AddHours(9 + n * 2).AddMinutes(random.Next(0, 60)),
                        CatalogNo = $"catalog{catalogNo++:00}",
                        BrandName = brands[random.Next(brands.Length)],
                        ItemCount = items,
                        SkuCount = items * random.Next(3, 10),
                        // Recent imports may still be in progress
                        Step = daysAgo <= 1 && n == count - 1 ? random.Next(1, 5) : 5,
                    });
                }
            }

            return rows;
        }
    }
}
