using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using StudentPredictionSystem.Models;
using StudentPredictionSystem.Services;

namespace StudentPredictionSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToLocal(returnUrl);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            ViewData["ReturnUrl"] = model.ReturnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _userService.Authenticate(model.Email, model.Password);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email address or password. Please check your credentials or use a 1-click demo account.");
                return View(model);
            }

            await SignInUserAsync(user, model.RememberMe);
            TempData["SuccessMessage"] = $"Welcome back, {user.FullName}! Successfully signed in as {user.Role}.";

            return RedirectToLocal(model.ReturnUrl);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickLogin(string role, string? returnUrl = null)
        {
            string email = role?.ToLowerInvariant() switch
            {
                "faculty" or "professor" => "prof.sharma@edupredict.ai",
                "advisor" => "dr.vance@edupredict.ai",
                "student" => "student.aarav@edupredict.ai",
                _ => "prof.sharma@edupredict.ai"
            };

            var user = _userService.GetByEmail(email);
            if (user != null)
            {
                await SignInUserAsync(user, isPersistent: true);
                TempData["SuccessMessage"] = $"Demo Session Activated: Signed in as {user.FullName} ({user.Role}).";
            }

            return RedirectToLocal(returnUrl);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToLocal(returnUrl);
            }

            ViewData["ReturnUrl"] = returnUrl;
            return View(new RegisterViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            ViewData["ReturnUrl"] = model.ReturnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!_userService.Register(model, out var errorMessage, out var newUser))
            {
                ModelState.AddModelError(string.Empty, errorMessage);
                return View(model);
            }

            // Automatically sign in upon successful registration
            await SignInUserAsync(newUser, isPersistent: true);
            TempData["SuccessMessage"] = $"Account created successfully! Welcome to EduPredict AI, {newUser.FullName}.";

            return RedirectToLocal(model.ReturnUrl);
        }

        [HttpPost]
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["InfoMessage"] = "You have been safely signed out. Thank you for using EduPredict AI.";
            return RedirectToAction("Welcome", "Home");
        }

        private async Task SignInUserAsync(User user, bool isPersistent)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("Department", user.Department),
                new Claim("Initials", user.Initials)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = isPersistent,
                ExpiresUtc = isPersistent ? DateTimeOffset.UtcNow.AddDays(7) : DateTimeOffset.UtcNow.AddHours(8)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
