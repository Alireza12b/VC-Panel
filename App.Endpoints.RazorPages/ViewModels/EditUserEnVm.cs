using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace App.Endpoints.RazorPages.UI.ViewModels
{
    public class EditUserEnVm
    {
        [BindProperty]
        [StringLength(32, ErrorMessage = "● Nickname shouldn't be more than 32 characters")]
        public string? ShowName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = " ● {0} field is empty")]
        [StringLength(32, ErrorMessage = "● Username shouldn't be more than 32 characters")]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = " ● {0} field is empty")]
        [EmailAddress(ErrorMessage = "● Email address is not valid")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [BindProperty]
        public IFormFile? ImgFile { get; set; }

        [BindProperty]
        public string? ImageFileName { get; set; }
    }
}
