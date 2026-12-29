
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using task5.Models;
using task5.Services;

namespace task5.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        private readonly IEmailVerificationService _emailVerificationService;
        private readonly IEmailQueue _emailQueue;

        public AccountController(
            IUserService userService,
            IEmailVerificationService emailVerificationService,
            IEmailQueue emailQueue)
        {
            _userService = userService;
            _emailVerificationService = emailVerificationService;
            _emailQueue = emailQueue;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var userId = await _userService.RegisterAsync(model);

                if (userId == null)
                {
                    ModelState.AddModelError("Email", "An account with this email already exists.");
                    return View(model);
                }

                var token = await _emailVerificationService.CreateTokenAsync(userId.Value);

                var confirmationLink = Url.Action(
                    nameof(ConfirmEmail),
                    "Account",
                    new { token },
                    Request.Scheme);

                await _emailQueue.QueueEmailAsync(model.Email, confirmationLink);

                ViewBag.Message = "Registration successful. Please check your email to verify your account.";
                return View();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Registration failed. Please try again later.");
                return View(model);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            bool isConfirmed = await _emailVerificationService.ConfirmEmailAsync(token);

            if (isConfirmed)
            {
                TempData["Message"] = "Email successfully confirmed.";
            }
            else
            {
                TempData["Message"] = "Invalid or expired confirmation link.";
            }

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _userService.LoginAsync(model);

                if (result.IsBlocked)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Your account has been blocked. Please contact the administrator.");

                    return View(model);
                }

                if (result.User == null)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Invalid email or password.");

                    return View(model);
                }

                var claims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, result.User.Id.ToString()),
                    new(ClaimTypes.Name, result.User.Name)
                };

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal);

                TempData.Remove("Message");

                return RedirectToAction("Index", "Users");
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "Your account was modified by another request. Please try logging in again.");

                return View(model);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Login failed. Please try again later.");

                return View(model);
            }
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
