using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using New_ShouhinKanri.Models.Master;
using New_ShouhinKanri.Services.Master;
using Microsoft.AspNetCore.Authorization;
namespace New_ShouhinKanri.Controllers
{
    [Authorize]
    // Master Data Management
    // URL: /Master/{Key}  ->  Views/Master/{Key}.cshtml
    //   Brand (M_CommonBrand), Season (M_Season), SupplierC (M_Supplier_C),
    //   SupplierT (M_Supplier_T), Year (M_Year), Maker (M_Maker)
    // Every page: entry, search, list, edit, delete. The table details are in MasterDefinitions.
    [Route("Master")]
    public class MasterController : Controller
    {
        private const int PageSize = 10;

        private readonly IMasterService _service;
        private readonly IStringLocalizer<SharedResource> _L;

        public MasterController(IMasterService service, IStringLocalizer<SharedResource> localizer)
        {
            _service = service;
            _L = localizer;
        }

        // ==================================
        // GET: one page per master
        // ==================================
        [HttpGet("Brand")]
        public Task<IActionResult> Brand(string? search, int page = 1, string? editId = null) =>
            ShowPage(MasterDefinitions.Brand, search, page, editId);

        [HttpGet("Season")]
        public Task<IActionResult> Season(string? search, int page = 1, string? editId = null) =>
            ShowPage(MasterDefinitions.Season, search, page, editId);

        [HttpGet("SupplierC")]
        public Task<IActionResult> SupplierC(string? search, int page = 1, string? editId = null) =>
            ShowPage(MasterDefinitions.SupplierC, search, page, editId);

        [HttpGet("SupplierT")]
        public Task<IActionResult> SupplierT(string? search, int page = 1, string? editId = null) =>
            ShowPage(MasterDefinitions.SupplierT, search, page, editId);

        [HttpGet("Year")]
        public Task<IActionResult> Year(string? search, int page = 1, string? editId = null) =>
            ShowPage(MasterDefinitions.Year, search, page, editId);

        [HttpGet("Maker")]
        public Task<IActionResult> Maker(string? search, int page = 1, string? editId = null) =>
            ShowPage(MasterDefinitions.Maker, search, page, editId);

        [HttpGet("Sport")]
        public Task<IActionResult> Sport(string? search, int page = 1, string? editId = null) =>
         ShowPage(MasterDefinitions.Sport, search, page, editId);

        [HttpGet("Segment")]
        public Task<IActionResult> Segment(string? search, int page = 1, string? editId = null) =>
           ShowPage(MasterDefinitions.Segment, search, page, editId);
        // ==================================
        // POST: /Master/{key}/Save  (insert or update)
        // ==================================
        [HttpPost("{key}/Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(string key, MasterEntry entry, string? search, int page = 1)
        {
            var def = MasterDefinitions.Find(key);
            if (def == null) return NotFound();

            try
            {
                TempData["Message"] = await _service.Save(def, entry);
            }
            catch (ArgumentException ex)
            {
                // Show the form again with the user's input and the error:
                // a field error goes under its text box (like Form List), any other next to the buttons
                var errorKey = ex is Services.FieldValidationException fieldError ? "Entry." + fieldError.Field : string.Empty;
                ModelState.AddModelError(errorKey, ex.Message);
                var model = await BuildModel(def, search, page);
                model.Entry = entry;
                return View(def.Key, model);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (DbUpdateException)
            {
                // e.g. the text is longer than the column allows
                ModelState.AddModelError(string.Empty,
                    _L["The {0} could not be saved. Please check the values (they may be too long).", _L[def.ItemName]].Value);
                var model = await BuildModel(def, search, page);
                model.Entry = entry;
                return View(def.Key, model);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = _L["An error occurred while saving the {0}.", _L[def.ItemName]].Value;
            }

            return RedirectToAction(def.Key, new { search, page });
        }

        //===================================
        //Check Code Exit
        //===================================
        [HttpGet("CheckCode")]
        public async Task<IActionResult> CheckCode( string key,string? code,string? currentCode)
        {
            var def = MasterDefinitions.Find(key);

            if (def == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(code))
                return Json(new { exists = false });

            bool exists = await _service.CodeExists(
                def,
                code.Trim(),
                currentCode
            );

            return Json(new { exists });
        }


        // ==================================
        // POST: /Master/{key}/Delete
        // ==================================
        [HttpPost("{key}/Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string key, string code, string? search, int page = 1)
        {
            var def = MasterDefinitions.Find(key);
            if (def == null) return NotFound();

            try
            {
                if (await _service.Delete(def, code))
                {
                    TempData["Message"] = _L["{0} {1} deleted successfully.", _L[def.ItemName], code].Value;
                }
                else
                {
                    TempData["ErrorMessage"] = _L["{0} {1} was not found.", _L[def.CodeLabel], code].Value;
                }
            }
            catch (DbUpdateException)
            {
                TempData["ErrorMessage"] = _L["{0} {1} cannot be deleted because it is in use.", _L[def.ItemName], code].Value;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = _L["An error occurred while deleting the {0}.", _L[def.ItemName]].Value;
            }

            return RedirectToAction(def.Key, new { search, page });
        }

        // ==================================
        // BUILD PAGE
        // ==================================
        private async Task<IActionResult> ShowPage(MasterDefinition def, string? search, int page, string? editId)
        {
            var model = await BuildModel(def, search, page);

            // Load the selected row into the entry form
            if (!string.IsNullOrWhiteSpace(editId))
            {
                var row = model.Rows.FirstOrDefault(r => r.Code == editId)
                          ?? await _service.Get(def, editId);

                if (row != null)
                {
                    model.Entry = new MasterEntry
                    {
                        Code = row.Code,
                        Name = row.Name,
                        Extra = row.Extra,
                        IsEdit = true
                    };
                }
                else
                {
                    TempData["ErrorMessage"] = _L["{0} {1} was not found.", _L[def.CodeLabel], editId].Value;
                }
            }

            return View(def.Key, model);
        }

        private async Task<MasterPageViewModel> BuildModel(MasterDefinition def, string? search, int page)
        {
            var result = await _service.Search(def, search, page, PageSize);

            return new MasterPageViewModel
            {
                Definition = def,
                // Text boxes stop at the real column size (varchar: full-width = 2 bytes)
                CodeColumn = _service.Limit(def, def.CodeProperty),
                NameColumn = _service.Limit(def, def.NameProperty),
                ExtraColumn = _service.Limit(def, def.ExtraProperty),
                Rows = result.Rows,
                Search = search,
                Page = result.Page,
                PageSize = PageSize,
                TotalCount = result.TotalCount
            };
        }
    }
}
