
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
        private readonly IPasswordResetService _passwordResetService;

        public AccountController(
            IUserService userService,
            IEmailVerificationService emailVerificationService,
            IEmailQueue emailQueue,
            IPasswordResetService passwordResetService)
        {
            _userService = userService;
            _emailVerificationService = emailVerificationService;
            _emailQueue = emailQueue;
            _passwordResetService = passwordResetService;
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

                await _emailQueue.QueueVerificationEmailAsync(model.Email, confirmationLink!);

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


        [AllowAnonymous]
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var token = await _passwordResetService.CreateResetTokenAsync(model.Email);
                if (token != null)
                {
                    var resetLink = Url.Action(
                        nameof(ResetPassword),
                        "Account",
                        new { token },
                        Request.Scheme);

                    await _emailQueue.QueuePasswordResetEmailAsync(model.Email, resetLink!);
                }

                ViewBag.Message = "If an account with this email exists, a password reset link has been sent.";
                return View();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Unable to process your request. Please try again later.");
                return View(model);
            }
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            return View(new ResetPasswordViewModel
            {
                Token = token ?? string.Empty
            });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _passwordResetService.ResetPasswordAsync(model.Token, model.NewPassword);

                if (!result)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "This password reset link is invalid, expired, or has already been used.");
                    return View(model);
                }

                TempData["Message"] = "Your password has been successfully reset. You can now log in.";
                return RedirectToAction(nameof(Login));
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Unable to reset your password. Please try again later.");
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
