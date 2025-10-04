using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Enums
{
    public enum PaymentStatus
    {
        Pending,
        Paid,
        Expired
    }
    public enum PaymentGateway
    {
        Nowpayments,
        Zarinpal
    }
    public enum PaymentType
    {
        BuyProduct,
        TopUpWallet
    }
}
