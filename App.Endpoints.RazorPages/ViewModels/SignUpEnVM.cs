using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using App.Endpoints.RazorPages.UI;
using System.Resources;
using System.ComponentModel;

using System.Text.RegularExpressions;
using Framework.Utilities;

namespace App.Endpoints.RazorPages.UI.ViewModels
{
    public class SignUpEnVM
    {
        [Required(ErrorMessage = "● You haven't entered Username")]
        [StringLength(32, ErrorMessage = "● Username must contains at least 4 characters", MinimumLength = 4)]
        public string UserName { get; set; }

        [BindProperty]
        [StringLength(32, ErrorMessage = "● Nickname must contains at last 32 characters")]
        public string? ShowName { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "● You haven't entered Email")]
        [EmailAddress(ErrorMessage = "● Email address is not valid ")]
        public string Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "● You haven't entered Password")]
        [DataType(DataType.Password)]
        [PasswordValidation]
        public string? Password { get; set; }

        [BindProperty]
        [MustBeTrue(ErrorMessage = "● You haven't accept out terms")]
        public bool ConfirmRules { get; set; }

        [BindProperty]
        [HiddenInput(DisplayValue = false)]
        public string GoogleCaptchaToken { get; set; }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class MustBeTrueAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            return value is bool && (bool)value;
        }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
    public class PasswordValidationAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is string password)
            {
                return !string.IsNullOrEmpty(password) && Regex.IsMatch(password, @"[A-Za-z]") && Regex.IsMatch(password, @"\d");
            }

            return false;
        }
    }

}
