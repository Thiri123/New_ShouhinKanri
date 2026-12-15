using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Models;

namespace New_ShouhinKanri.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ILogger<DashboardController> logger)
        {
            _logger = logger;
        }

        // The Dashboard opens on the first item import step (カタログ品番存在チェック)
        public IActionResult Index()
        {
            //return RedirectToAction("CatalogItemCheck", "ItemImport");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
