using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace App.Endpoints.RazorPages.ViewModels
{
    public class BuyCheatVM
    {
        public int Id { get; set; }

        [BindProperty]
        [PaymentMethodValidator(ErrorMessage = "")]
        public string SelectedPaymentMethod { get; set; }

        [BindProperty]
        public bool IsWalletSelected { get; set; }

        [BindProperty]
        [SelectedDaysValidator]
        public int SelectedDays { get; set; }

        public string? Title { get; set; }

        [BindProperty]
        public List<BuyCheatOptionVM> CheatOptions { get; set; }

        public int? FullPriceRial { get; set; } = 1;

        public float? FullPriceUSD { get; set; } = 1;

    }

    public class BuyCheatOptionVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int IRRPrice { get; set; }
        public float USDPrice { get; set; }
        public bool IsSelected { get; set; }
    }


    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public class SelectedDaysValidator : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is int days)
            {
                if (days == 30 || days == 60 || days == 90 || days == 120)
                {
                    return true;
                }
            }
           
            return false;
        }
    }

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = true)]
    public class PaymentMethodValidator : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            if (value is string method)
            {
                if (method.Equals("dollar", StringComparison.OrdinalIgnoreCase) || 
                    method.Equals("rial", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
