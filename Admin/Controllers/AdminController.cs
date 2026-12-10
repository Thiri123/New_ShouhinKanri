using Microsoft.AspNetCore.Mvc;

namespace New_ShouhinKanri.Admin.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Login()
        {
            return View("~/Admin/Views/Login.cshtml");

        }
    }
}
