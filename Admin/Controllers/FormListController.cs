using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Admin;
using Microsoft.AspNetCore.Authorization;
namespace New_ShouhinKanri.Admin.Controllers
{
    // Admin only (normal users get the Access Denied page)
    [Authorize(Roles = UserRoles.AdminRole)]
    // URL: /Admin/FormList
    // Views: Admin/Views/FormList/ (table: M_Program)
    [Route("Admin/[controller]")]
    public class FormListController : Controller
    {
        // Forms can only be added: Edit / Delete are disabled on screen and refused here.
        // Set to true to allow them again (the view reads this too).
        public static readonly bool CanEditOrDelete = false;

        private const int PageSize = 8;
        private const string ViewPath = "~/Admin/Views/FormList/Index.cshtml";

        private readonly IFormListService _service;
        private readonly IStringLocalizer<SharedResource> _L;

        public FormListController(IFormListService service, IStringLocalizer<SharedResource> localizer)
        {
            _service = service;
            _L = localizer;
        }

        // ==================================
        // GET: /Admin/FormList
        // ==================================
        [HttpGet("")]
        public async Task<IActionResult> Index(string? search, int page = 1, int? editId = null)
        {
            // One database call: the database is on a remote server, so every
            // extra query adds a network round trip (~150-300 ms).
            // The edit form and the next Form ID come from this same list.
            var allForms = await _service.GetFormList();
            var model = BuildModel(allForms, search, page);

            // Load the selected form into the Entry form
            if (editId.HasValue && !CanEditOrDelete)
            {
                TempData["ErrorMessage"] = _L["Forms cannot be edited or deleted."].Value;
                return RedirectToAction(nameof(Index), new { search, page });
            }

            if (editId.HasValue)
            {
                var form = allForms.FirstOrDefault(f => f.FormId == editId.Value);

                if (form != null)
                {
                    model.Entry = new FormEntryViewModel
                    {
                        FormId = form.FormId,
                        FormName = form.FormName,
                        DisplayName = form.DisplayName,
                        Path = form.Path,
                        IsEdit = true,
                    };
                }
                else
                {
                    TempData["ErrorMessage"] = _L["Form ID {0} was not found.", editId].Value;
                }
            }

            if (!model.Entry.IsEdit)
            {
                // New entry: suggest the next Form ID (the list has every form).
                // Form IDs are 1-999: past 999, suggest the first free number instead
                int next = allForms.Count == 0 ? 1 : allForms.Max(f => f.FormId) + 1;
                if (next > 999)
                {
                    var used = allForms.Select(f => f.FormId).ToHashSet();
                    next = Enumerable.Range(1, 999).FirstOrDefault(id => !used.Contains(id));
                }
                model.Entry.FormId = next == 0 ? null : next;
            }

            return View(ViewPath, model);
        }

        // ==================================
        // POST: SAVE (insert or update)
        // ==================================
        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(FormListViewModel model, string? search, int page = 1)
        {
            var entry = model.Entry;

            if (entry.IsEdit && !CanEditOrDelete)
            {
                TempData["ErrorMessage"] = _L["Forms cannot be edited or deleted."].Value;
                return RedirectToAction(nameof(Index), new { search, page });
            }

            if (!ModelState.IsValid)
            {
                // Show the form again with the user's input and the errors
                var redisplay = BuildModel(await _service.GetFormList(), search, page);
                redisplay.Entry = entry;
                return View(ViewPath, redisplay);
            }

            try
            {
                if (entry.IsEdit)
                {
                    // UPDATE
                    if (await _service.UpdateForm(entry))
                    {
                        TempData["Message"] = _L["Form {0} updated successfully!", entry.FormId?.ToString() ?? ""].Value;
                    }
                    else
                    {
                        TempData["ErrorMessage"] = _L["Form update failed. Form ID {0} was not found.", entry.FormId?.ToString() ?? ""].Value;
                    }
                }
                else
                {
                    // INSERT
                    if (await _service.InsertForm(entry))
                    {
                        TempData["Message"] = _L["Form {0} inserted successfully!", entry.FormId?.ToString() ?? ""].Value;
                    }
                    else
                    {
                        TempData["ErrorMessage"] = _L["Form insertion failed."].Value;
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Keep the user's input on screen; a field error goes under its text box (like User Management)
                var key = ex is Services.FieldValidationException fieldError ? "Entry." + fieldError.Field : string.Empty;
                ModelState.AddModelError(key, ex.Message);
                var redisplay = BuildModel(await _service.GetFormList(), search, page);
                redisplay.Entry = entry;
                return View(ViewPath, redisplay);
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = _L["An error occurred while saving form information."].Value;
            }

            return RedirectToAction(nameof(Index), new { search, page });
        }

        [HttpGet("CheckFormId")]
        public async Task<IActionResult> CheckFormId(int formId)
        {
            var forms = await _service.GetFormList();

            bool exists = forms.Any(x => x.FormId == formId);

            return Json(new { exists });
        }
        // ==================================
        // POST: DELETE FORM
        // ==================================
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? search, int page = 1)
        {
            if (!CanEditOrDelete)
            {
                TempData["ErrorMessage"] = _L["Forms cannot be edited or deleted."].Value;
                return RedirectToAction(nameof(Index), new { search, page });
            }

            try
            {
                // Users who had the form in Form Access lose it too
                int? users = await _service.DeleteForm(id);

                if (users == null)
                {
                    TempData["ErrorMessage"] = _L["Form ID {0} was not found.", id].Value;
                }
                else if (users == 0)
                {
                    TempData["Message"] = _L["Form {0} deleted successfully.", id].Value;
                }
                else
                {
                    TempData["Message"] = (users == 1
                        ? _L["Form {0} deleted. Access was removed from {1} user.", id, users]
                        : _L["Form {0} deleted. Access was removed from {1} users.", id, users]).Value;
                }
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = _L["An error occurred while deleting the form."].Value;
            }

            return RedirectToAction(nameof(Index), new { search, page });
        }

        // ==================================
        // BUILD FORM LIST PAGE
        // ==================================
        private static FormListViewModel BuildModel(List<MProgram> allForms, string? search, int page)
        {
            IEnumerable<MProgram> query = allForms;

            // Search: Form ID, Form Name, Display Name, Path
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();

                query = query.Where(f =>
                    f.FormId.ToString().Contains(keyword) ||
                    (f.FormName ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (f.DisplayName ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    (f.Path ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase));
            }

            var list = query.ToList();
            var totalCount = list.Count;
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));

            page = Math.Clamp(page, 1, totalPages);

            return new FormListViewModel
            {
                Forms = list
                    .OrderBy(f => f.FormId)
                    .Skip((page - 1) * PageSize)
                    .Take(PageSize)
                    .ToList(),

                Search = search,
                Page = page,
                PageSize = PageSize,
                TotalCount = totalCount,
                FirstItem = totalCount == 0 ? 0 : (page - 1) * PageSize + 1,
                LastItem = Math.Min(page * PageSize, totalCount),
            };
        }
    }





}
