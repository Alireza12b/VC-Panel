using App.Domain.Core.Products.Contracts.Services;
using App.Domain.Core.Products.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin,Customer")]
    public class ShopModel : PageModel
    {
        private readonly ICheatServices _cheatServices;

        public ShopModel(ICheatServices cheatServices)
        {
            _cheatServices = cheatServices;
        }
        public IEnumerable<CheatDTO> Cheats { get; set; }
        public async Task OnGet(CancellationToken cancellationToken)
        {
            var result = await _cheatServices.GetAllCheats(cancellationToken);
            Cheats = result.Data;
            if(!result.IsSuccess)
                TempData["Message"] = result.Message;
        }
    }
}
