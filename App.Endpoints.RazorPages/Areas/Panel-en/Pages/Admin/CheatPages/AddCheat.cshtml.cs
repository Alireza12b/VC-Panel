using App.Domain.AppServices;
using App.Domain.Core.Products.Contracts.Services;
using App.Domain.Core.Products.DTOs;
using App.Domain.Core.Products.Entities;
using App.Endpoints.RazorPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin")]
    public class AddCheatModel : PageModel
    {
        private readonly ICheatServices _cheatServices;

        public AddCheatModel(ICheatServices cheatServices)
        {
            _cheatServices = cheatServices;
        }

        [BindProperty]
        public AddCheatVM Cheat { get; set; }

        public void OnGet()
        {
            Cheat = new AddCheatVM()
            {
                CheatOptions = new List<CheatOptionVM>()
            };
        }

        public async Task OnPost(CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                if(Cheat.Image == null)
                {
                    TempData["Message"] = "Image is required!";
                    TempData["IsSuccess"] = false;
                    return;
                }
                var response = await ImageUploader.UploadProcess(Cheat.Image, "thumbnails");
                var newCheat = new CheatDTO()
                {
                    IsActive = Cheat.IsActive,
                    EnDescription = Cheat.EnDescription,
                    FaDescription = Cheat.FaDescription,
                    Title = Cheat.Title,
                    ImagePath = response.Path
                };

                foreach(var cheatOption in Cheat.CheatOptions)
                {
                    newCheat.CheatOptions.Add(new CheatOption()
                    {
                        Title = cheatOption.Title,
                        IRRPrice = cheatOption.IRRPrice,
                        USDPrice = cheatOption.USDPrice,
                        IsFree = cheatOption.IsFree
                    });
                }

                var result = await _cheatServices.CreateCheat(newCheat, cancellationToken);

                TempData["Message"] = result.Message;
                TempData["IsSuccess"] = result.IsSuccess;
                if (result.IsSuccess)
                    Cheat = new AddCheatVM()
                    {
                        CheatOptions = new List<CheatOptionVM>()
                    };
            }
        }
    }
}
