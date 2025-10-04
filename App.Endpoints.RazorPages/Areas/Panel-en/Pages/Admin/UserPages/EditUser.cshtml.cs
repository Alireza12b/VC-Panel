using App.Domain.AppServices;
using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.DTOs;
using App.Endpoints.RazorPages.UI.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace App.Endpoints.RazorPages.UI.Areas.Panel_en.Pages
{
    [Authorize(Roles = "Admin")]
    public class EditUserModel : PageModel
    {
        public AdminEditUserVM EditUserVM { get; set; }
        UserDTO userDTO;

        private readonly IUserAppServices _userAppServices;

        public EditUserModel(IUserAppServices userAppServices)
        {
            _userAppServices = userAppServices;
        }

        public async Task OnGet(Guid id, CancellationToken cancellationToken)
        {
            Guid userId = id;
            userDTO = await _userAppServices.GetUserByIdAsync(userId, cancellationToken);
            var uservm = new AdminEditUserVM
            {
                Id = userId,
                Email = userDTO.Email,
                PhoneNumber = userDTO.Phone,
                ShowName = userDTO.ShowName,
                UserName = userDTO.UserName,
                ImageFileName = userDTO.ImageFileName,
            };

            EditUserVM = uservm;
        }

        public async Task<IActionResult> OnPostEdit(AdminEditUserVM editUserVM, CancellationToken cancellationToken)
        {
            if (ModelState.IsValid)
            {
                Guid userId = new Guid(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                userDTO = await _userAppServices.GetUserByIdAsync(userId, cancellationToken);
                string previousImageFileName = userDTO.ImageFileName;

                var userDto = new UserDTO()
                {
                    Id = editUserVM.Id,
                    Email = editUserVM.Email,
                    Phone = editUserVM.PhoneNumber,
                    ShowName = editUserVM.ShowName,
                    UserName = editUserVM.UserName,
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

                await OnGet(userDto.Id ,cancellationToken);

                if (!result.IsSuccess)
                {
                    ModelState.AddModelError(string.Empty, result.MessageEn);
                    return default;
                }
                else
                {
                    TempData["SuccessMessage"] = "اطلاعات کاربر با موفقیت بروز شد !";
                    return default;
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "خطا پردازش اطلاعات");
                return default;
            }
        }
    }
}
