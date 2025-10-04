using App.Domain.Core.Users.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.UI.Areas.Account_fa.Pages
{
    public class Logout_faModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly ILogger<Logout_faModel> _logger;

        public Logout_faModel(SignInManager<User> signInManager, ILogger<Logout_faModel> logger, UserManager<User> userManager)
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
            return Redirect("/fa/login");
        }
    }
}
