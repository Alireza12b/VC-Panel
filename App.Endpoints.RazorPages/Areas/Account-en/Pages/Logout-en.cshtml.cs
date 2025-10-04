using App.Domain.Core.Users.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.UI.Areas.Account_en.Pages
{
    public class Logout_enModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<Logout_enModel> _logger;

        public Logout_enModel(SignInManager<User> signInManager, ILogger<Logout_enModel> logger)
        {
            _signInManager = signInManager;
            _logger = logger;
        }

        public async Task<IActionResult> OnGet()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId != null)
            {
                _logger.LogInformation("User with ID {UserId} logged out.", userId);
            }
            else
            {
                _logger.LogWarning("User ID could not be determined during logout.");
            }

            await _signInManager.SignOutAsync();
            return Redirect("/en/login");
        }
    }
}
