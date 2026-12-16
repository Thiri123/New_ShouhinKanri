using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using New_ShouhinKanri.Models.ItemImport;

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

        // =====================================================
        // DESIGN SAMPLE DATA
        // TODO: remove when the actions load real data.
        // View() with no argument renders ViewData.Model, so the sample
        // is set here and the actions above stay unchanged.
        // =====================================================
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            var action = context.RouteData.Values["action"]?.ToString();
            if (string.Equals(action, nameof(ProductSkuDetails), StringComparison.OrdinalIgnoreCase))
            {
                ViewData.Model = BuildProductSkuDetailsSample();
            }
        }

        // Step 2 sample: 3 maker items expanded to SKUs (size x color)
        private static ProductSkuDetailsViewModel BuildProductSkuDetailsSample()
        {
            var model = new ProductSkuDetailsViewModel
            {
                CatalogNo = "catalog01",
                BrandCd = "0265",
                BrandName = "ローチェ",
                CapitalCd = "テニック",
                CapitalName = "オースクリエイト",
                CapitalLongName = "【テニック】オースクリエイト",
            };

            var items = new[]
            {
                new { Page = "002", Maker = "ABC-009", Name = "レディースゲームシャツ（ABC-009）",
                      Segment = "090", SegmentName = "ウェア（レディース）",
                      Skus = new[] { ("L", "青"), ("S", "黄"), ("M", "黄"), ("L", "黄"), ("S", "白"), ("M", "白"), ("M", "青"), ("L", "白"), ("S", "青") } },
                new { Page = "002", Maker = "ABC-012", Name = "レディーススコート（ABC-012）",
                      Segment = "090", SegmentName = "ウェア（レディース）",
                      Skus = new[] { ("M", "黒"), ("L", "黒"), ("S", "白"), ("M", "白"), ("L", "白"), ("L", "紺"), ("S", "黒"), ("M", "紺"), ("S", "紺") } },
                new { Page = "003", Maker = "ABC-015", Name = "レディースハット（ABC-015）",
                      Segment = "130", SegmentName = "アクセサリ・小物",
                      Skus = new[] { ("Free", "NAVY") } },
            };

            var no = 0;
            var code = 1652740;
            var jan = 0;
            var tempJan = 0;
            foreach (var item in items)
            {
                foreach (var (size, color) in item.Skus)
                {
                    no++;
                    code++;

                    // First SKU of ABC-009 and the hat have a temporary JAN (仮JAN)
                    var isTemp = no == 1 || item.Maker == "ABC-015";
                    var janCd = isTemp
                        ? $"25{++tempJan:00000000000}"
                        : $"4912345{++jan:000000}";

                    model.Rows.Add(new ProductSkuRow
                    {
                        No = no,
                        Flag = isTemp ? 1 : null,
                        BaseAdminCd = code.ToString(),
                        SalesAdminCd = code.ToString(),
                        CatalogPage = item.Page,
                        MakerItem = item.Maker,
                        ItemCd = "roc-" + item.Maker,
                        ItemName = item.Name,
                        SizeName = size,
                        ColorName = color,
                        JanCd = janCd,
                        SportsCd = "010",
                        SportsName = "テニス",
                        SegmentCd = item.Segment,
                        SegmentName = item.SegmentName,
                        WebItemName = item.Name,
                        ReleaseDate = new DateOnly(2026, 2, 1),
                        SalesStartDate = new DateOnly(2026, 2, 15),
                        AddedNote = "",
                        ChangedNote = "0",
                        AddedCatalog = model.CatalogNo + "-" + item.Page,
                        ChangedCatalog = model.CatalogNo + "-" + item.Page,
                    });
                }
            }

            return model;
        }
    }
}
