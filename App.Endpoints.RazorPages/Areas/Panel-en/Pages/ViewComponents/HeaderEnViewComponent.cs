using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using App.Endpoints.RazorPages.UI.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_en.Pages.ViewComponents
{
    public class HeaderEnViewComponent : ViewComponent
    {
        private readonly IUserAppServices _userAppServices;
        private readonly IMemoryCache _memoryCache;
        private readonly string cacheKey = "userCacheKey";

        public HeaderEnViewComponent(IUserAppServices userAppServices, IMemoryCache memoryCache)
        {
            _userAppServices = userAppServices;
            _memoryCache = memoryCache;
        }

        public async Task<IViewComponentResult> InvokeAsync(CancellationToken cancellationToken)
        {
            if (_memoryCache.TryGetValue(cacheKey, out UserVM userdto))
            {
                var cached = _memoryCache.Get<UserVM>("userCacheKey");
                return View(cached);
            }
            else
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

                    var cacheEntryOptions = new MemoryCacheEntryOptions()
                        .SetSlidingExpiration(TimeSpan.FromSeconds(60))
                        .SetAbsoluteExpiration(TimeSpan.FromSeconds(3600))
                        .SetPriority(CacheItemPriority.Normal);

                    _memoryCache.Set(cacheKey, userVm, cacheEntryOptions);

                    return View(userVm);
                }

                return Content("User Not Found");

            }

        }
    }
}
