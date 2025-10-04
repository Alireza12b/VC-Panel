using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.Contracts.Services;
using App.Endpoints.RazorPages.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin")]
    public class UsersModel : PageModel
    {
        public List<UserVM> UserVM = new List<UserVM>();

        private readonly IUserServices _userServices;

        public UsersModel(IUserServices userServices)
        {
            _userServices = userServices;
        }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }
        public int CurrentPage { get; set; }
        public int ItemsPerPage { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages
        {
            get
            {
                return (int)Math.Ceiling((double)TotalItems / ItemsPerPage);
            }
        }


        public async Task OnGet(CancellationToken cancellationToken, int page = 1, int pageSize = 20)
        {
            var usersDto = await _userServices.GetPaginatedUsers(page, pageSize, cancellationToken, SearchTerm);

            foreach (var user in usersDto.Users)
            {
                var userVm = new UserVM()
                {
                    Id = user.Id,
                    Email = user.Email,
                    Phone = user.Phone,
                    ShowName = user.ShowName,
                    UserName = user.UserName,
                    ImageFileName = user.ImageFileName,
                    IsActive = user.IsActive,
                    IsRemoved = user.IsRemoved,
                    RegisterDate = user.RegisterDate,
                    Customer = user.Customer,
                    Roles = user.Roles,
                    SystemSpecification = user.SystemSpecification
                };

                UserVM.Add(userVm);
            }

            CurrentPage = usersDto.CurrentPage;
            ItemsPerPage = usersDto.ItemsPerPage;
            TotalItems = usersDto.TotalItems;
        }

        public async Task<IActionResult> OnPostDelete(Guid id, CancellationToken cancellationToken)
        {

            await _userServices.DeleteUser(id, cancellationToken);


            return RedirectToPage("users");
        }

        public async Task<IActionResult> OnPostActive(Guid id, CancellationToken cancellationToken)
        {

            await _userServices.ActiveUser(id, cancellationToken);


            return RedirectToPage("users");
        }

        public async Task<IActionResult> OnPostDeActive(Guid id, CancellationToken cancellationToken)
        {

            await _userServices.DeActiveUser(id, cancellationToken);


            return RedirectToPage("users");
        }
    }
}
