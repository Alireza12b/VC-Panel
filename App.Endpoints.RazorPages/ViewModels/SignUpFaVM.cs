using App.Endpoints.RazorPages.UI.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace App.Endpoints.RazorPages.ViewModels
{
    public class SignUpFaVM
    {
        [Required(ErrorMessage = "● نام کاربری را وارد نکرده اید")]
        [StringLength(32, ErrorMessage = "● نام کاربری باید حداقل شامل 4 حرف باشد", MinimumLength = 4)]
        public string UserName { get; set; }

        [BindProperty]
        [StringLength(32, ErrorMessage = "● نام نمایشی حداکثر باید شامل 32 حرف باشد ")]
        public string? ShowName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "● ایمیل را وارد نکرده اید")]
        [EmailAddress(ErrorMessage = "● آدرس ایمیل را وارد کنید")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "● کلمه عبور را وارد کنید")]
        [DataType(DataType.Password)]
        [PasswordValidation]
        public string? Password { get; set; }

        [BindProperty]
        [MustBeTrue(ErrorMessage = "● شرایط را نپذیرفته اید")]
        public bool ConfirmRules { get; set; }

        [BindProperty]
        [HiddenInput(DisplayValue = false)]
        public string GoogleCaptchaToken { get; set; }
    }
}
