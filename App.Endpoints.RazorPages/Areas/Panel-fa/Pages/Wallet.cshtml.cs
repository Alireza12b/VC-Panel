using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.Areas.Panel_fa.Pages
{
    public class WalletModel : PageModel
    {
        [Authorize(Roles = "Admin,Customer")]
        public void OnGet()
        {
        }
    }
}
