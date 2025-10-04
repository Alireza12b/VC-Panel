using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_fa.Pages
{
    [Authorize(Roles = "Admin,Customer")]
    public class ShopModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
