using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using New_ShouhinKanri.Models.ItemImport;
using New_ShouhinKanri.Services.Admin;
using System.Threading.Tasks;


namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    public class ItemImportController : Controller
    {
        private readonly ICatalogCheckService _service;
        public ItemImportController(ICatalogCheckService service)
        {
            _service = service;
        }
        // Step 1: カタログ品番存在チェック
        public async Task<IActionResult> CatalogItemCheck()
        {
            ViewBag.YearList = await _service.GetYearList();
            ViewBag.SeasonList=await _service.GetSeasonList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CatalogItemCheck(ItemManagementViewModel model)
        {
            // Check if all Data Annotations and custom errors passed
            if (!ModelState.IsValid)
            {
                // Return the view with the current model so user inputs and error messages display
                return View(model);
            }

            return RedirectToAction("ProductSkuDetails");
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
            else if (string.Equals(action, nameof(SkuPricingDetails), StringComparison.OrdinalIgnoreCase))
            {
                ViewData.Model = BuildSkuPricingDetailsSample();
            }
            else if (string.Equals(action, nameof(Confirmation), StringComparison.OrdinalIgnoreCase))
            {
                ViewData.Model = BuildConfirmationSample();
            }
        }

        // Step 4 sample: the Step 3 SKUs grouped by item as a size x color matrix
        private static ConfirmationViewModel BuildConfirmationSample()
        {
            var step3 = BuildSkuPricingDetailsSample();
            var model = new ConfirmationViewModel
            {
                CatalogNo = step3.CatalogNo,
                BrandCd = step3.BrandCd,
                BrandName = step3.BrandName,
            };

            // JAN codes come from the Step 2 sample
            var step2Jans = BuildProductSkuDetailsSample().Rows.ToDictionary(r => r.SalesAdminCd, r => r.JanCd);

            // Initial size order; sizes not listed here go to the end
            var sizeOrder = new List<string> { "XS", "S", "M", "L", "XL", "Free" };

            foreach (var group in step3.Rows.GroupBy(r => r.ItemCd))
            {
                var first = group.First();
                var item = new ConfirmationItem
                {
                    CatalogPage = first.CatalogPage,
                    ItemCd = first.ItemCd,
                    ItemName = first.ItemName,
                    BrandName = step3.BrandName,
                    YearName = "2025",
                    SeasonName = "SS",
                    SportsName = first.SportsName,
                    SegmentName = first.SegmentName,
                    PriceWithTax = first.ListPriceWithTax,
                    Sizes = group.Select(r => r.SizeName).Distinct()
                                 .OrderBy(s => sizeOrder.IndexOf(s) is var i && i >= 0 ? i : int.MaxValue)
                                 .ToList(),
                    Colors = group.Select(r => r.ColorName).Distinct().ToList(),
                };

                foreach (var sku in group)
                {
                    item.Jans[(sku.SizeName, sku.ColorName)] = step2Jans[sku.SalesAdminCd];
                }

                model.Items.Add(item);
            }

            return model;
        }

        // Step 3 sample: the Step 2 SKUs with prices.
        // ABC-009 and ABC-015 are priced; ABC-012 is not priced yet.
        private static SkuPricingDetailsViewModel BuildSkuPricingDetailsSample()
        {
            var step2 = BuildProductSkuDetailsSample();
            var model = new SkuPricingDetailsViewModel
            {
                CatalogNo = step2.CatalogNo,
                BrandCd = step2.BrandCd,
                BrandName = step2.BrandName,
                CapitalCd = step2.CapitalCd,
                CapitalName = step2.CapitalName,
                CapitalLongName = step2.CapitalLongName,
            };

            // メーカー品番 -> (税抜定価, 割引率%, 原価)
            var prices = new Dictionary<string, (decimal ListPrice, decimal? Discount, decimal? Cost)>
            {
                ["ABC-009"] = (8000, 30, 4000),
                ["ABC-012"] = (5000, null, null),
                ["ABC-015"] = (3000, 20, 1500),
            };

            foreach (var sku in step2.Rows)
            {
                var (listPrice, discount, cost) = prices[sku.MakerItem];
                var listPriceWithTax = Math.Floor(listPrice * 1.1m);
                decimal? salesPrice = discount.HasValue
                    ? Math.Floor(listPriceWithTax * (100 - discount.Value) / 100)
                    : null;

                model.Rows.Add(new SkuPricingRow
                {
                    No = sku.No,
                    Flag = sku.Flag,
                    BaseAdminCd = sku.BaseAdminCd,
                    SalesAdminCd = sku.SalesAdminCd,
                    CatalogPage = sku.CatalogPage,
                    MakerItem = sku.MakerItem,
                    ItemCd = sku.ItemCd,
                    ItemName = sku.ItemName,
                    SizeName = sku.SizeName,
                    ColorName = sku.ColorName,
                    // ABC-015 is already registered: show its 元販売価格 / 元原価
                    OriginalSalesPrice = sku.MakerItem == "ABC-015" ? Math.Floor(listPriceWithTax * 0.9m) : null,
                    OriginalCost = sku.MakerItem == "ABC-015" ? 1600 : null,
                    ListPriceWithTax = listPriceWithTax,
                    ListPrice = listPrice,
                    SalesPrice = salesPrice,
                    DiscountRate = discount,
                    NewSalesPrice = salesPrice,
                    Cost = cost,
                    NewCost = cost,
                    SportsName = sku.SportsName,
                    SegmentName = sku.SegmentName,
                });
            }

            return model;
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
