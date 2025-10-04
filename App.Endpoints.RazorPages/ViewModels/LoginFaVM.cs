using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace App.Endpoints.RazorPages.UI.ViewModels
{
    public class LoginFaVM
    {
        [BindProperty]
        [Required(ErrorMessage = "● ایمیل یا نام کاربری را وارد نکرده اید")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "● کلمه عبور را وارد نکرده اید")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [BindProperty]
        public bool IsPersistent { get; set; }

        [BindProperty]
        [HiddenInput(DisplayValue = false)]
        public string GoogleCaptchaToken { get; set; }
    }
}
