using App.Domain.Core.Products.Contracts.Services;
using App.Domain.Core.Products.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages.Cheat
{
    [Authorize(Roles = "Admin")]
    public class CheatsModel : PageModel
    {
        private readonly ICheatServices _cheatServices;

        public CheatsModel(ICheatServices cheatServices)
        {
            _cheatServices = cheatServices;
        }

        public IEnumerable<CheatDTO> Cheats { get; set; }


        public async Task OnGet(CancellationToken cancellationToken)
        {
            var result = await _cheatServices.GetAllCheats(cancellationToken);
            Cheats = result.Data;
        }

        public async Task<IActionResult> OnGetChangeStatus(int id, CancellationToken cancellationToken)
        {
            var cheat = await _cheatServices.GetCheatById(id, cancellationToken);
            TempData["Message"] = cheat.Message;
            TempData["IsSuccess"] = cheat.IsSuccess;
            if (!cheat.IsSuccess)
                return RedirectToPage("Cheats");

            cheat.Data.IsActive = !cheat.Data.IsActive;
            var result = await _cheatServices.UpdateCheat(cheat.Data, cancellationToken);
            TempData["Message"] = cheat.Message;
            TempData["IsSuccess"] = cheat.IsSuccess;

            return RedirectToPage("Cheats");
        }
    }
}
