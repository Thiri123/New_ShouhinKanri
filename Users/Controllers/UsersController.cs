using Microsoft.AspNetCore.Mvc;

namespace New_ShouhinKanri.Users.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult UsersStep1()
        {
            return View("~/Users/Views/UsersStep1.cshtml");
        }
    }
}
