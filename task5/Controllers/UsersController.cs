using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using task5.Services;

namespace task5.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Block(List<Guid> userIds)
        {
            if (userIds == null || userIds.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var count = await _userService.BlockUsersAsync(userIds);

                TempData["Message"] = $"{count} users blocked successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Message"] = "Some users were changed. Please refresh the page.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unblock(List<Guid> userIds)
        {
            if (userIds == null || userIds.Count == 0)
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var count = await _userService.UnblockUsersAsync(userIds);

                TempData["Message"] = $"{count} user unblocked successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Message"] = "Some users were changed by another request. Please refresh the page.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(List<Guid> userIds)
        {
            if (userIds == null || userIds.Count == 0)
            {
                TempData["Message"] = "Select at least one user.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var count = await _userService.DeleteUsersAsync(userIds);

                TempData["Message"] = $"{count} users deleted successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Message"] = "Some users were changed by another request. Please refresh the page.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUnverified()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();

                var userIds = users
                    .Where(u => u.Status == "unverified")
                    .Select(u => u.Id)
                    .ToList();

                var count = await _userService.DeleteUsersAsync(userIds);

                TempData["Message"] = $"{count} unverified user deleted successfully.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Message"] = "Some users were changed by another request. Please refresh the page.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
