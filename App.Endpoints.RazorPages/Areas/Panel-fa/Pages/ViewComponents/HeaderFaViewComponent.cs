using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.Entities;
using App.Endpoints.RazorPages.UI.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_fa.Pages.ViewComponents
{
    public class HeaderFaViewComponent : ViewComponent
    {
        private readonly IUserAppServices _userAppServices;

        public HeaderFaViewComponent(IUserAppServices userAppServices)
        {
            _userAppServices = userAppServices;
        }

        public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken)
        {
            Guid userId = new Guid(HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var user = await _userAppServices.GetUserByIdAsync(userId, cancellationToken);

            var userVm = new UserVM()
            {
                Email = user.Email,
                UserName = user.UserName,
                Phone = user.Phone,
                ShowName = user.ShowName,
                IsActive = user.IsActive,
                ImageFileName = user.ImageFileName,
                RegisterDate = user.RegisterDate,
                Customer = user.Customer,
            };

            if (user != null)
            {
                return View(userVm);
            }
            
            return Content("User Not Found");
        }
    }
}
