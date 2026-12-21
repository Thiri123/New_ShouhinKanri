using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Services.Auth;
using New_ShouhinKanri.ViewModels.Auth;
using System.Security.Claims;
using New_ShouhinKanri.Filters;

namespace New_ShouhinKanri.Controllers
{

    [Authorize]
    // Login / Logout / Access Denied are not forms: no Form Access check
    [SkipFormAccess]
    public class AuthController : Controller
    {
        private readonly ShouhinKanriDbContext _context;
        private readonly IPasswordService _passwordService;

        public AuthController(
            ShouhinKanriDbContext context,
            IPasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            return View();
        }

        // =========================
        // Login - POST
        // =========================
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Find user
            var user = _context.MUsers.FirstOrDefault(
                x => x.UserId == model.UserID &&
                     x.DeleteDateTime == null
            );

            // Check user and password
            var storedPassword = user?.Password;

            if (user == null ||
                string.IsNullOrWhiteSpace(user.UserId) ||
                string.IsNullOrEmpty(storedPassword))
            {
                ModelState.AddModelError(
                     "",
                     "ユーザー名またはパスワードが正しくありません。"
                 );


                return View(model);
            }

            // Verify Password
            bool isValid = _passwordService.VerifyPassword(
                user,
                storedPassword,
                model.Password
            );

            if (!isValid)
            {
                ModelState.AddModelError(
                    "",
                    "ユーザー名またはパスワードが正しくありません。"
                );

                return View(model);
            }

            // Create Authentication Claims
            var claims = new List<Claim>
    {
        new Claim(
            ClaimTypes.NameIdentifier,
            user.UserId
        ),

        new Claim(
            ClaimTypes.Name,
            user.UserName ?? ""
        )
    };

            // Add Role Claim
            if (user.Role.HasValue)
            {
                claims.Add(new Claim(
                    ClaimTypes.Role,
                    user.Role.Value.ToString()
                ));
            }

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                 CookieAuthenticationDefaults.AuthenticationScheme,
                 principal,
                 new AuthenticationProperties
                 {
                     IsPersistent = model.RememberMe,
                     ExpiresUtc = model.RememberMe
                         ? DateTimeOffset.UtcNow.AddDays(30)
                         : null
                 });
           

            HttpContext.Session.SetInt32("Role", user.Role ?? 0);
            
            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }

        // Logged in, but the page needs a role the user does not have (e.g. admin pages)
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

       


    }
}
