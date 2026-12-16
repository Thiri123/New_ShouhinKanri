using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using New_ShouhinKanri.Data;
using New_ShouhinKanri.Models;
using New_ShouhinKanri.Services.Auth;
using New_ShouhinKanri.ViewModels.Auth;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;

namespace New_ShouhinKanri.Controllers
{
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


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // =========================
        // Login - POST
        // =========================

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
                x => x.UserName == model.UserName &&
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
                    "Invalid username or password."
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
                    "Invalid username or password."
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

            // Sign in
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            // TODO: sign out once authentication is implemented.
            return RedirectToAction(nameof(SignUp));
        }

        // =========================
        // Sign Up - GET
        // =========================
        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        // =========================
        // Sign Up - POST
        // =========================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check duplicate username
            bool exists = await _context.MUsers.AnyAsync(
                x => x.UserName == model.UserName &&
                     x.DeleteDateTime == null
            );

            if (exists)
            {
                ModelState.AddModelError(
                    "UserName",
                    "Username already exists."
                );

                return View(model);
            }

            // Generate new UserId
            var existingIds = await _context.MUsers
                .Select(u => u.UserId)
                .ToListAsync();

            int lastUserId = existingIds
                .Select(id => int.TryParse(id, out int number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max();

            if (lastUserId >= 9999)
            {
                ModelState.AddModelError(
                    "",
                    "User ID limit has been reached."
                );

                return View(model);
            }

            string newUserId = (lastUserId + 1).ToString("D4");

            // Create new user
            var user = new MUser
            {
                UserId = newUserId,

                UserName = model.UserName,

                Password = string.Empty,

                Role = 0,

                CreatedDateTime = DateTime.Now,

                DeleteDateTime = null
            };

            // Hash Password
            user.Password = _passwordService.HashPassword(
                user,
                model.Password
            );

            // Save to database
            _context.MUsers.Add(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Registration successful. Please login.";

            return RedirectToAction("Login");
        }


    }
}
