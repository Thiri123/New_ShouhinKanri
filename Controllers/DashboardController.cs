using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Models;
using Microsoft.AspNetCore.Authorization;
using New_ShouhinKanri.Filters;
using New_ShouhinKanri.Services.Dashboard;
namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    // Every logged-in user can open the Dashboard (it is not a form in Form Access)
    [SkipFormAccess]
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;
        private readonly IDashboardService _service;

        public DashboardController(ILogger<DashboardController> logger, IDashboardService service)
        {
            _logger = logger;
            _service = service;
        }

        // period: day (今日) | week (1週間) | month (1ヶ月)
        // or a date range chosen by the user: from / to (period = custom)
        public async Task<IActionResult> Index(string? period, DateOnly? from, DateOnly? to)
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

            return View(new DashboardViewModel
            {
                Period = period,
                From = from.Value,
                To = to.Value,
                History = await _service.GetImportHistory(from.Value, to.Value),
            });
        }

        // Log popup of one import job (wwwroot/js/import-log.js): T_ImportLog rows as JSON, newest first
        [HttpGet]
        public async Task<IActionResult> ImportLog(int importId)
        {
            if (importId <= 0) return BadRequest();
            return Json(await _service.GetImportLog(importId));
        }

        // Longest range for the date filter (about one year)
        private const int MaxRangeDays = 366;

        // Open without login, so errors before login can still be shown
        [AllowAnonymous]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
