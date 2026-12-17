
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using New_ShouhinKanri.Models.Admin;
using New_ShouhinKanri.Services.Admin;

namespace New_ShouhinKanri.Admin.Controllers
{
    [Route("Admin/[controller]")]
    public class UserManagementController : Controller
    {
        private const int PageSize = 8;

        private readonly IUserManagementService _service;

        public UserManagementController(
            IUserManagementService service)
        {
            _service = service;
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
                    "User ID must contain exactly 4 letters or numbers.");
            }

            // Password required only when inserting
            if (!entry.IsEdit &&
                string.IsNullOrWhiteSpace(entry.Password))
            {
                ModelState.AddModelError(
                    "Entry.Password",
                    "Password is required.");
            }

            if (!ModelState.IsValid)
            {
                model.Users = await _service.GetUserList();
                return View(nameof(Index), model);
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
                            "User updated successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] =
                            "User update failed. User ID was not found.";
                    }
                }
                else
                {
                    var users = await _service.GetUserList();

                    bool isDuplicate = users.Any(u =>
                        string.Equals(
                            u.UserId,
                            entry.UserId,
                            StringComparison.OrdinalIgnoreCase));

                    if (isDuplicate)
                    {
                        TempData["ErrorMessage"] =
                            "This UserID already exists. Please enter a different UserID.";

                        return RedirectToAction(nameof(Index));
                    }
                    // INSERT
                    bool result = await _service.M_User_Insert(entry);
                    if (result)
                    {
                        TempData["Message"] =
                           "User inserted successfully!";
                    }
                    else
                    {
                        TempData["ErrorMessage"] =
                           "User insertion failed.";
                    }
                    //if (result == 0)
                    //{
                    //    TempData["Message"] =
                    //        "User inserted successfully!";
                    //}
                    //else
                    //{
                    //    TempData["ErrorMessage"] =
                    //        "User insertion failed.";
                    //}
                }
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] =
                    "An error occurred while saving user information.";
            }

            return RedirectToAction(nameof(Index));
        }
        // ==================================
        // POST: DELETE USER
        // ==================================

        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            await _service.DeleteUser(id);

            TempData["Message"] = $"User {id} deleted successfully.";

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
