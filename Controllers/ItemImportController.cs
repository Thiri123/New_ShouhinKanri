using Microsoft.AspNetCore.Mvc;

namespace New_ShouhinKanri.Controllers
{
    public class ItemImportController : Controller
    {
        // Step 1: カタログ品番存在チェック
        public IActionResult CatalogItemCheck()
        {
            return View();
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
