using App.Domain.Core.Products.DTOs;
using App.Endpoints.RazorPages.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin,Customer")]
    public class WalletModel : PageModel
    {
        [BindProperty]
        public WalletChargeVM ChargeVM { get; set; }

        public void OnGet()
        {
            if (ModelState.IsValid)
            {

            }
        }
    }
}
