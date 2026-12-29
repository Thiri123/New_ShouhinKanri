using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Filters;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.ItemImport;
using New_ShouhinKanri.Services.Admin;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;


namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    // Called by the Item Import pages (brand / maker search, Excel export):
    // users need the Item Import form (Path /ItemImport) in Form Access
    [FormAccess("/ItemImport")]
    [Route("api/[controller]")]
    [ApiController]
    public class ItemImportApiController : ControllerBase
    {
        private readonly ICatalogCheckService _service;
        public ItemImportApiController(ICatalogCheckService service)
        {
            _service = service;
        }

        [HttpGet("GetBrandNameByBrandCD")]
        public async Task<IActionResult> GetBrandNameByBrandCD(string id)
        {
            MCommonBrand brand = await _service.GetBrandNameByBrandCD(id);
            return Ok(brand);
        }

        // Brand search popup (Views/Shared/_BrandSearchModal.cshtml)
        [HttpGet("SearchBrands")]
        public async Task<IActionResult> SearchBrands(string? keyword)
        {
            var brands = await _service.SearchBrands(keyword);
            return Ok(brands.Select(b => new { b.BrandCd, b.BrandName, b.BrandPrefix }));
        }

        // Maker search popup (Views/Shared/_MakerSearchModal.cshtml)
        [HttpGet("SearchMakers")]
        public async Task<IActionResult> SearchMakers(string? keyword)
        {
            var makers = await _service.SearchMakers(keyword);
            return Ok(makers.Select(m => new { m.MakerCd, m.MakerName }));
        }

        // Supplier search popup (Views/Shared/_SupplierSearchModal.cshtml)
        // type: C = Capital (M_Supplier_C), T = Tennic (M_Supplier_T)
        [HttpGet("SearchSuppliers")]
        public async Task<IActionResult> SearchSuppliers(string? type, string? keyword)
        {
            var suppliers = await _service.SearchSuppliers(type, keyword);
            return Ok(suppliers.Select(s => new { s.SupplierCd, s.SupplierName }));
        }

        // Lookup popup (Views/Shared/_LookupSearchModal.cshtml)
        // type: year (M_Year), season (M_Season), sport (M_Sport), segment (M_Segment)
        [HttpGet("SearchLookup")]
        public async Task<IActionResult> SearchLookup(string? type, string? keyword)
        {
            try
            {
                var items = await _service.SearchLookup(type, keyword);
                return Ok(items.Select(x => new { x.Code, x.Name }));
            }
            catch (ArgumentException)
            {
                return BadRequest();
            }
        }

        // ==================================
        // POST: api/ItemImportApi/ExportExcel
        // The table as it is on screen -> .xlsx file (Catalog Item Check: Export button)
        // ==================================
        [HttpPost("ExportExcel")]
        public IActionResult ExportExcel([FromBody] ExcelExportRequest request)
        {
            if (request.Headers.Count == 0 || request.Rows.Count == 0)
            {
                return BadRequest();
            }

            using var workbook = new XLWorkbook();
            // Excel sheet names: at most 31 characters, none of [ ] : * ? / \
            var sheetName = string.Concat((request.SheetName ?? "").Split('[', ']', ':', '*', '?', '/', '\\')).Trim();
            if (sheetName.Length == 0) sheetName = "Sheet1";
            var sheet = workbook.Worksheets.Add(sheetName.Length > 31 ? sheetName[..31] : sheetName);
            var numeric = request.NumericColumns.ToHashSet();
            int columnCount = request.Headers.Count;

            // Header row
            for (int c = 0; c < columnCount; c++)
            {
                sheet.Cell(1, c + 1).Value = request.Headers[c];
            }
            var header = sheet.Range(1, 1, 1, columnCount);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.FromHtml("#DDEBF7");
            header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // Data rows: text, except numeric columns
            for (int r = 0; r < request.Rows.Count; r++)
            {
                var row = request.Rows[r];
                for (int c = 0; c < columnCount; c++)
                {
                    var cell = sheet.Cell(r + 2, c + 1);
                    var value = c < row.Cells.Count ? row.Cells[c] ?? "" : "";

                    if (numeric.Contains(c) &&
                        decimal.TryParse(value.Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
                    {
                        cell.Value = number;
                        cell.Style.NumberFormat.Format = "#,##0";
                    }
                    else
                    {
                        cell.SetValue(value);
                        cell.Style.NumberFormat.Format = "@";   // keep as text ("001" stays "001")
                    }
                }

                if (row.Highlight)
                {
                    sheet.Range(r + 2, 1, r + 2, columnCount).Style.Fill.BackgroundColor = XLColor.FromHtml("#FCE4E4");
                }
            }

            var table = sheet.Range(1, 1, request.Rows.Count + 1, columnCount);
            table.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            table.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            sheet.SheetView.FreezeRows(1);
            sheet.Range(1, 1, request.Rows.Count + 1, columnCount).SetAutoFilter();
            sheet.Columns(1, columnCount).AdjustToContents(1, Math.Min(request.Rows.Count + 1, 500));

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);

            var fileName = string.IsNullOrWhiteSpace(request.FileName) ? "Export" : request.FileName.Trim();
            fileName = string.Concat(fileName.Split(Path.GetInvalidFileNameChars())) + ".xlsx";

            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        [HttpGet("GetItemListByMakerItem")]
        public async Task<IActionResult> GetItemListByMakerItem(string brandPrefix,string makerItems)
        {
            List<MakerItemList> makerItemList=await _service.GetItemListByMakerItem(brandPrefix,makerItems);
            return Ok(makerItemList);
        }

        /// <summary>
        /// Get SportName By SportsCD
        /// </summary>
        /// <param name="sportCD"></param>
        /// <returns></returns>
        [HttpGet("GetSportsNameBySportCD")]
        public async Task<IActionResult> GetSportsNameBySportCD(string sportCD)
        {
            MSport sport = await _service.GetSportsNameBySportCD(sportCD);
            return Ok(sport);
        }

        /// <summary>
        /// Get SegmentName By SegmentCD
        /// </summary>
        /// <param name="segmentCd"></param>
        /// <returns></returns>
        [HttpGet("GetSegmentNameBySegmentCD")]
        public async Task<IActionResult> GetSegmentNameBySegmentCD(string segmentCd)
        {
            MSegment segment = await _service.GetSegmentNameBySegmentCD(segmentCd);
            return Ok(segment);
        }
        /// <summary>
        /// Check if exist imported maker item
        /// </summary>
        /// <param name="BrandCD"></param>
        /// <param name="CatalogNo"></param>
        /// <returns></returns>
        [HttpGet("IsExistImportItem")]
        public async Task<IActionResult> IsExistImportItem(string BrandCD,string CatalogNo)
        {
            bool result = await _service.IsExistImportItem(BrandCD,CatalogNo);
            return Ok(result);
        }
        /// <summary>
        /// Import excel file
        /// </summary>
        /// <param name="request"></param>
        /// <param name="ct"></param>
        /// <returns></returns>
        [HttpPost("ImportMakerItems")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ImportMakerItems(
            [FromForm] ImportExcelRequest request,
            CancellationToken ct)
        {
            if (request.File is null || request.File.Length == 0)
                return BadRequest("File is required.");

            await using var stream = request.File.OpenReadStream();
            DataTable dt = ToDataTable(stream);
            List<MakerItemList> itemList = await SaveImportExcelData(dt,request.BrandCd,request.CatalogNo);
            return Ok(itemList);
        }

        public async Task<List<MakerItemList>> SaveImportExcelData(DataTable dtimportitem, string BrandCD, string CatalogNo)
        {
           return await _service.SaveImportExcelData(dtimportitem, BrandCD, CatalogNo);            
        }
        /// <summary>
        /// Change excel data to Datatable
        /// </summary>
        /// <param name="stream"></param>
        /// <param name="sheetName"></param>
        /// <returns></returns>
        public static DataTable ToDataTable(Stream stream, string? sheetName = null)
        {
                if (stream.CanSeek) stream.Position = 0;

                using var wb = new XLWorkbook(stream);
                var ws = sheetName is null ? wb.Worksheets.First() : wb.Worksheet(sheetName);
                var range = ws.RangeUsed();
                var dt = new DataTable();

                if (range is null) return dt;

                int firstCol = range.FirstColumn().ColumnNumber();
                int lastCol = range.LastColumn().ColumnNumber();
                int firstRow = range.FirstRow().RowNumber();
                int lastRow = range.LastRow().RowNumber();

                // 1. Headers
                for (int c = firstCol; c <= lastCol; c++)
                    dt.Columns.Add(ws.Cell(firstRow, c).GetString().Trim());

                // 2. Data (indexed columns stay aligned even if trailing cells are empty)
                for (int r = firstRow + 1; r <= lastRow; r++)
                    dt.Rows.Add(Enumerable.Range(firstCol, lastCol - firstCol + 1)
                        .Select(c => (object)ws.Cell(r, c).GetString().Trim())
                        .ToArray());

                return dt;
        }
        }
}
