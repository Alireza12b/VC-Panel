using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Entities
{
    public class SubscriptionOption
    {
        public int SubscriptionId { get; set; }
        public Subscription Subscription { get; set; }

        public int CheatOptionId { get; set; }
        public CheatOption CheatOption { get; set; }
    }
}
