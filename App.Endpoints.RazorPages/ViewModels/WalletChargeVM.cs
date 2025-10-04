using App.Domain.Core.Products.Enums;

namespace App.Endpoints.RazorPages.ViewModels
{
    public class WalletChargeVM
    {
        public PaymentGateway Gateway { get; set; }
        public string Amount { get; set; }
    }
}
