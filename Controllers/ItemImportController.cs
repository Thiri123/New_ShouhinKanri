using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Services.Admin;
using New_ShouhinKanri.Models.ItemImport;

namespace New_ShouhinKanri.Controllers
{
    public class ItemImportController : Controller
    {
        private readonly ICatalogCheckService _service;
        public ItemImportController(ICatalogCheckService service)
        {
            _service = service;
        }

        // Step 1: カタログ品番存在チェック
        public IActionResult CatalogItemCheck()
        {
            ItemManagementViewModel model=new ItemManagementViewModel();
            return View(model);
        }       

        // Step 2: SKU詳細設定（商品）
        public IActionResult ProductSkuDetails()
        {
            return View();
        }

        // Step 3: SKU詳細設定（金額）
        public IActionResult SkuPricingDetails()
        {
            return View();
        }

        // Step 4: 確認
        public IActionResult Confirmation()
        {
            return View();
        }
    }
}
