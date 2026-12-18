
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Localization;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Admin;
using Microsoft.AspNetCore.Authorization;

namespace New_ShouhinKanri.Admin.Controllers
{
    // Admin only (normal users get the Access Denied page)
    [Authorize(Roles = UserRoles.AdminRole)]
    [Route("Admin/[controller]")]
    public class UserManagementController : Controller
    {
        private const int PageSize = 8;

        private readonly IUserManagementService _service;
        private readonly IStringLocalizer<SharedResource> _L;

        public UserManagementController(
            IUserManagementService service,
            IStringLocalizer<SharedResource> localizer)
        {
            _service = service;
            _L = localizer;
        }

        // ==================================
        // GET: /Admin/UserManagement
        // ==================================

        [HttpGet("")]
        public async Task<IActionResult> Index(string? search,int page = 1,string? editId = null)
        {
            var model = await BuildModel(search, page);

            // Load selected user into Entry form
            if (!string.IsNullOrWhiteSpace(editId))
            {
                var user = model.Users.FirstOrDefault(
                    u => u.UserId == editId);

                // If not in current page, search all records
                if (user == null)
                {
                    var allUsers = await _service.GetUserList();

                    user = allUsers.FirstOrDefault(
                        u => u.UserId == editId);
                }

                if (user != null)
                {
                    model.Entry = new UserEntryViewModel
                    {
                        UserId = user.UserId,
                        UserName = user.UserName,
                        Role = user.Role,
                        IsEdit = true
                    };
                }
            }

            return View(
                "~/Admin/Views/UserManagement/Index.cshtml",
                model);
        }

        // Save or Update

        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(UserManagementViewModel model)
        {
            var entry = model.Entry;

            // UserID validation
            if (string.IsNullOrWhiteSpace(entry.UserId) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    entry.UserId, @"^[A-Za-z0-9]{4}$"))
            {
                ModelState.AddModelError(
                    "Entry.UserId",
                    _L["User ID must contain exactly 4 letters or numbers."].Value);
            }

            // Password required only when inserting
            if (!entry.IsEdit &&
                string.IsNullOrWhiteSpace(entry.Password))
            {
                ModelState.AddModelError(
                    "Entry.Password",
                    _L["Password is required."].Value);
            }

            // Check existing User ID when inserting
            if (!entry.IsEdit &&
                !string.IsNullOrWhiteSpace(entry.UserId) &&
                System.Text.RegularExpressions.Regex.IsMatch(
                    entry.UserId, @"^[A-Za-z0-9]{4}$"))
            {
                var users = await _service.GetUserList();

                bool isDuplicate = users.Any(u =>
                    string.Equals(
                        u.UserId,
                        entry.UserId,
                        StringComparison.OrdinalIgnoreCase));

                if (isDuplicate)
                {
                    ModelState.AddModelError(
                        "Entry.UserId",
                        _L["This User ID already exists. Please enter a different User ID."].Value);
                }
            }

            // If validation fails, return the same page
            if (!ModelState.IsValid)
            {
                // Rebuild the page with 8-row pagination
                var pageModel = await BuildModel(model.Search, model.Page);

                // Keep the values entered by the user
                pageModel.Entry = model.Entry;

                return View(nameof(Index), pageModel);
            }

            try
            {
                if (entry.IsEdit)
                {
                    // UPDATE
                    bool result = await _service.UpdateUser(entry);

                    if (result)
                    {
                        TempData["Message"] =
                            _L["User updated successfully!"].Value;
                    }
                    else
                    {
                        TempData["ErrorMessage"] =
                            _L["User update failed. User ID was not found."].Value;
                    }
                }
                else
                {
                    // INSERT
                    bool result = await _service.M_User_Insert(entry);

                    if (result)
                    {
                        TempData["Message"] =
                            _L["User inserted successfully!"].Value;
                    }
                    else
                    {
                        TempData["ErrorMessage"] =
                            _L["User insertion failed."].Value;
                    }
                }
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    _L["An error occurred while saving user information."].Value;
            }

            return RedirectToAction(nameof(Index));
        }

        //[HttpPost("Save")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Save(UserManagementViewModel model)
        //{
        //    var entry = model.Entry;

        //    // UserID validation
        //    if (string.IsNullOrWhiteSpace(entry.UserId) ||
        //        !System.Text.RegularExpressions.Regex.IsMatch(
        //            entry.UserId, @"^[A-Za-z0-9]{4}$"))
        //    {
        //        ModelState.AddModelError(
        //            "Entry.UserId",
        //            _L["User ID must contain exactly 4 letters or numbers."].Value);
        //    }

        //    // Password required only when inserting
        //    if (!entry.IsEdit &&
        //        string.IsNullOrWhiteSpace(entry.Password))
        //    {
        //        ModelState.AddModelError(
        //            "Entry.Password",
        //            _L["Password is required."].Value);
        //    }

        //    if (!ModelState.IsValid)
        //    {
        //        model.Users = await _service.GetUserList();
        //        return View(nameof(Index), model);
        //    }

        //    try
        //    {
        //        if (entry.IsEdit)
        //        {
        //            // UPDATE
        //            bool result = await _service.UpdateUser(entry);

        //            if (result)
        //            {
        //                TempData["Message"] =
        //                    _L["User updated successfully!"].Value;
        //            }
        //            else
        //            {
        //                TempData["ErrorMessage"] =
        //                    _L["User update failed. User ID was not found."].Value;
        //            }
        //        }
        //        else
        //        {
        //            var users = await _service.GetUserList();

        //            bool isDuplicate = users.Any(u =>
        //                string.Equals(
        //                    u.UserId,
        //                    entry.UserId,
        //                    StringComparison.OrdinalIgnoreCase));

        //            if (isDuplicate)
        //            {
        //                TempData["ErrorMessage"] =
        //                    _L["This User ID already exists. Please enter a different User ID."].Value;

        //                return RedirectToAction(nameof(Index));
        //            }
        //            // INSERT
        //            bool result = await _service.M_User_Insert(entry);
        //            if (result)
        //            {
        //                TempData["Message"] =
        //                   _L["User inserted successfully!"].Value;
        //            }
        //            else
        //            {
        //                TempData["ErrorMessage"] =
        //                   _L["User insertion failed."].Value;
        //            }
        //        }
        //    }
        //    catch (ArgumentException ex)
        //    {
        //        TempData["ErrorMessage"] = ex.Message;
        //    }
        //    catch (Exception)
        //    {
        //        TempData["ErrorMessage"] =
        //            _L["An error occurred while saving user information."].Value;
        //    }

        //    return RedirectToAction(nameof(Index));
        //}
        // ==================================
        // POST: DELETE USER
        // ==================================

        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteUser(id);

            TempData["Message"] = _L["User {0} deleted successfully.", id].Value;

            return RedirectToAction(nameof(Index));
        }
        // ==================================
        // BUILD USER MANAGEMENT PAGE
        // ==================================
        private async Task<UserManagementViewModel> BuildModel(string? search,int page)
        {
            var allUsers = await _service.GetUserList();

            IEnumerable<UserListModel> query = allUsers;

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                string keyword = search.Trim();

                query = query.Where(u =>
                    (u.UserName ?? "").Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (u.UserId ?? "").Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Total count
            int totalCount = query.Count();

            // Pagination
            int totalPages = Math.Max(
                1,
                (int)Math.Ceiling(
                    totalCount / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);
            int firstItem = totalCount == 0
                         ? 0
                    : (page - 1) * PageSize + 1;

            int lastItem = Math.Min(page * PageSize, totalCount);


            page = Math.Clamp(page, 1, totalPages);

            return new UserManagementViewModel
            {
                NextUserId = string.Empty,

                Users = query
                    .OrderBy(u => u.UserId)
                    .Skip((page - 1) * PageSize)
                    .Take(PageSize)
                    .ToList(),

                Search = search,
                Page = page,
                PageSize = PageSize,
                TotalCount = totalCount,
                FirstItem = firstItem,
                LastItem = lastItem
            };
        }
    }
}
