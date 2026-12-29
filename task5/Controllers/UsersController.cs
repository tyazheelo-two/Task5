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

                TempData["Message"] = count > 0
                    ? $"{count} users successfully blocked."
                    : "No users were blocked. The selected users may have already been blocked or changed by another administrator. Please refresh the page.";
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

                TempData["Message"] = count > 0
                    ? $"{count} users successfully unblocked."
                    : "No users were unblocked. The selected users may have already been unblocked or changed by another administrator. Please refresh the page.";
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

                TempData["Message"] = count > 0
                    ? $"{count} users successfully deleted."
                    : "No users were deleted. The selected users may have already been deleted or changed by another administrator. Please refresh the page.";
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

                if (userIds.Count == 0)
                {
                    TempData["Message"] = "There are no unverified users to delete.";
                    return RedirectToAction(nameof(Index));
                }

                var count = await _userService.DeleteUsersAsync(userIds);

                TempData["Message"] = count > 0
                    ? $"{count} unverified users deleted successfully."
                    : "No unverified users were deleted. The selected users may have already been deleted or changed by another administrator. Please refresh the page.";
            }
            catch (DbUpdateConcurrencyException)
            {
                TempData["Message"] = "Some users were changed by another request. Please refresh the page.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
