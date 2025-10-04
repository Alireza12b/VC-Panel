using App.Domain.Core.Products.Contracts.Services;
using App.Endpoints.RazorPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin,Customer")]
    public class BuyCheatModel : PageModel
    {

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ICheatServices _cheatServices;
        private readonly IOrderServices _orderServices;

        public BuyCheatModel(IHttpClientFactory httpClientFactory, ICheatServices cheatServices, IOrderServices orderServices)
        {
            _httpClientFactory = httpClientFactory;
            _cheatServices = cheatServices;
            _orderServices = orderServices;
        }

        [BindProperty]
        public BuyCheatVM BuyCheatVM { get; set; }

        public async Task<IActionResult> OnGet(int id, CancellationToken cancellationToken)
        {
            var cheat = await _cheatServices.GetCheatById(id, cancellationToken);
            if(!cheat.IsSuccess)
            {
                TempData["Message"] = cheat.Message;
                TempData["IsSuccess"] = cheat.IsSuccess;
                return RedirectToPage("Shop");
            }

            BuyCheatVM = new BuyCheatVM()
            {
                CheatOptions = cheat.Data.CheatOptions.Select(c => new BuyCheatOptionVM()
                {
                    Id = c.Id,
                    IRRPrice = c.IRRPrice,
                    USDPrice = c.USDPrice,
                    Title = c.Title,
                    IsSelected = false
                }).ToList(),
                Title = cheat.Data.Title
            };
            return Page();
        }

        public async Task<IActionResult> OnPostBuy(CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                
            }
            return default;
        }
    }
}
