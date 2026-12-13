using Microsoft.AspNetCore.Mvc;

namespace New_ShouhinKanri.Controllers
{
    public class AuthController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string userName, string password)
        {
            // TODO: check the user against M_User and sign in.
            // Until then, stay on the login page.
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // TODO: sign out once authentication is implemented.
            return RedirectToAction(nameof(Login));
        }
    }
}
