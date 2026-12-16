using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Models.Admin;

namespace New_ShouhinKanri.Admin.Controllers
{
    // URL: /Admin/UserManagement
    // Views: Admin/Views/UserManagement/ (table: M_User)
    [Route("Admin/[controller]")]
    public class UserManagementController : Controller
    {
        private const int PageSize = 10;

        // TODO: replace with ShouhinKanriDbContext.MUsers once the database is connected
        private static readonly List<MUser> SampleUsers = new()
        {
            new MUser { UserId = "1", UserName = "Alice Johnson", Role = UserRoles.Admin, CreatedDateTime = new DateTime(2025, 7, 1, 10, 30, 0) },
            new MUser { UserId = "2", UserName = "Bob Smith", Role = UserRoles.User, CreatedDateTime = new DateTime(2025, 6, 28, 14, 20, 0) },
            new MUser { UserId = "3", UserName = "Charlie Brown", Role = UserRoles.User, CreatedDateTime = new DateTime(2025, 6, 25, 9, 15, 0) },
            new MUser { UserId = "4", UserName = "Diana Lee", Role = UserRoles.User, CreatedDateTime = new DateTime(2025, 6, 20, 16, 40, 0) },
            new MUser { UserId = "1011", UserName = "Ethan Davis", Role = UserRoles.User, CreatedDateTime = new DateTime(2025, 6, 18, 11, 25, 0) },
        };

        // GET /Admin/UserManagement?search=&page=&editId=
        [HttpGet("")]
        public IActionResult Index(string? search, int page = 1, string? editId = null)
        {
            var model = BuildModel(search, page);

            // Edit icon: load the user into the entry form
            if (!string.IsNullOrEmpty(editId))
            {
                var user = SampleUsers.FirstOrDefault(u => u.UserId == editId);
                if (user != null)
                {
                    model.Entry = new UserEntryViewModel
                    {
                        UserId = user.UserId,
                        UserName = user.UserName,
                        Role = user.Role ?? UserRoles.User
                    };
                }
            }

            return View(model);
        }

        // POST /Admin/UserManagement/Save
        [HttpPost("Save")]
        [ValidateAntiForgeryToken]
        public IActionResult Save([Bind(Prefix = "Entry")] UserEntryViewModel entry)
        {
            if (!entry.IsEdit && string.IsNullOrWhiteSpace(entry.Password))
            {
                ModelState.AddModelError("Entry.Password", "Password is required.");
            }

            if (!ModelState.IsValid)
            {
                var model = BuildModel(null, 1);
                model.Entry = entry;
                return View(nameof(Index), model);
            }

            // TODO: insert or update M_User (store a hashed password, never plain text)
            TempData["Message"] = $"User \"{entry.UserName}\" was not saved: the database is not connected yet.";

            return RedirectToAction(nameof(Index));
        }

        // POST /Admin/UserManagement/Delete/5
        [HttpPost("Delete/{id:int}")]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(string id)
        {
            // TODO: delete (or set DeleteDateTime on) the M_User row
            TempData["Message"] = $"User {id.PadLeft(4, '0')} was not deleted: the database is not connected yet.";

            return RedirectToAction(nameof(Index));
        }

        private UserManagementViewModel BuildModel(string? search, int page)
        {
            var query = SampleUsers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                query = query.Where(u =>
                    (u.UserName ?? "").Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                   (u.UserId ?? "").PadLeft(4, '0').Contains(keyword));
            }

            var totalCount = query.Count();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            return new UserManagementViewModel
            {
                NextUserId = SampleUsers
                            .Select(u => int.TryParse(u.UserId, out int id) ? id : 0)
                            .DefaultIfEmpty(0)
                            .Max() + 1,
                Users = query.OrderBy(u => u.UserId).Skip((page - 1) * PageSize).Take(PageSize).ToList(),
                Search = search,
                Page = page,
                PageSize = PageSize,
                TotalCount = totalCount
            };
        }
    }
}
