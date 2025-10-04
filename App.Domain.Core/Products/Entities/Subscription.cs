using App.Domain.Core.Users.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Entities
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }
        public string License { get; set; }
        public int SubscriptionDays { get; set; }
        public DateTime ExpireDate { get; set; }

        [ForeignKey(nameof(Order))]
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        [ForeignKey(nameof(Cheat))]
        public int CheatId { get; set; }
        public virtual Cheat Cheat { get; set; }

        public virtual SystemSpecification? SystemSpecification { get; set; }

        public virtual ICollection<SubscriptionOption> SubscriptionOptions { get; set; }
    }
}
