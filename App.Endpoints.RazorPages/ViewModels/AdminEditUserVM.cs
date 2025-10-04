using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace App.Endpoints.RazorPages.UI.ViewModels
{
    public class AdminEditUserVM
    {
        [BindProperty]
        public Guid Id { get; set; }

        [BindProperty]
        [StringLength(32, ErrorMessage = "● نام نمایشی نباید بیشتر از 32 کاراکتر باشد")]
        public string? ShowName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = " ● {0} را وارد نکرده اید ")]
        [StringLength(32, ErrorMessage = "● نام کاربری نباید بیشتر از 32 کاراکتر باشد")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = " ● {0} را وارد نکرده اید ")]
        [EmailAddress(ErrorMessage = "● آدرس ایمیل معتبر نمی باشد")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [BindProperty]
        [IranPhoneNumberValidationAttribute2(ErrorMessage = " ● شماره تلفن معتبر نمیباشد")]
        public string? PhoneNumber { get; set; }

        [BindProperty]
        public IFormFile? ImgFile { get; set; }

        [BindProperty]
        public string? ImageFileName { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public class IranPhoneNumberValidationAttribute2 : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is string phoneNumber)
            {
                return !string.IsNullOrEmpty(phoneNumber) && Regex.IsMatch(phoneNumber, @"09(1[0-9]|3[1-9]|2[1-9])-?[0-9]{3}-?[0-9]{4}");
            }
            else if (value == null)
            {
                return true;
            }

            return false;
        }
    }
}
