using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace App.Endpoints.RazorPages.UI.ViewModels
{
    public class LoginEnVM
    {
        [BindProperty]
        [Required(ErrorMessage = "● You haven't entered Username or Email")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "● You haven't entered Password")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [BindProperty]
        public bool IsPersistent { get; set; }

        [BindProperty]
        [HiddenInput(DisplayValue = false)]
        public string GoogleCaptchaToken { get; set; }
    }
}
