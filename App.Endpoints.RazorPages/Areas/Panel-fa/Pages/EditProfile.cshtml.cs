using App.Domain.AppServices;
using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_fa.Pages
{
    [Authorize(Roles = "Admin,Customer")]
    public class EditProfileModel : PageModel
    {
        public EditUserFaVM EditUserVM { get; set; }
        UserDTO userDTO;

        private readonly IUserAppServices _userAppServices;

        public EditProfileModel(IUserAppServices userAppServices)
        {
            _userAppServices = userAppServices;
        }

        public async Task OnGet(CancellationToken cancellationToken)
        {
            Guid userId = new Guid(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            userDTO = await _userAppServices.GetUserByIdAsync(userId, cancellationToken);
            var uservm = new EditUserFaVM
            {
                Email = userDTO.Email,
                ShowName = userDTO.ShowName,
                UserName = userDTO.UserName,
                PhoneNumber = userDTO.Phone,
                ImageFileName = userDTO.ImageFileName,
            };

            EditUserVM = uservm;
        }

        public async Task<IActionResult> OnPostEdit(EditUserFaVM editUserVM, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                Guid userId = new Guid(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                userDTO = await _userAppServices.GetUserByIdAsync(userId, cancellationToken);
                string previousImageFileName = userDTO.ImageFileName;

                var userDto = new UserDTO()
                {
                    Id = userId,
                    Email = editUserVM.Email,
                    ShowName = editUserVM.ShowName,
                    UserName = editUserVM.UserName,
                    Phone = editUserVM.PhoneNumber,
                    ImageFileName = ""
                };
                if (editUserVM.ImgFile != null)
                {
                    var imageResponse = await ImageUploader.UploadProcess(editUserVM.ImgFile);
                    userDto.ImageFileName = imageResponse.IsSuccess ? imageResponse.Path : "DefaultPic.png";

                    if (!string.Equals(previousImageFileName, "DefaultPic.png", StringComparison.OrdinalIgnoreCase))
                    {
                        var deleteResponse = await ImageUploader.DeleteProcess(previousImageFileName);
                        if (!deleteResponse.IsSuccess)
                        {
                            ModelState.AddModelError(string.Empty, deleteResponse.MessageFa);
                            return default;
                        }
                    }
                }
                else
                {
                    userDto.ImageFileName = previousImageFileName;
                }

                var result = await _userAppServices.Update(userDto, cancellationToken);

                await OnGet(cancellationToken);

                if (!result.IsSuccess)
                {
                    ModelState.AddModelError(string.Empty, result.MessageEn);
                    return default;
                }
                else
                {
                    TempData["SuccessMessage"] = "اطلاعات اکانت با موفقیت بروز شد !";
                    return default;
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "خطا در هنگام پردازش اطلاعات !");
                return default;
            }
        }
    }
}
