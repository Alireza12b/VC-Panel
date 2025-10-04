using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Entities
{
    public class CheatOption
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public float USDPrice { get; set; }
        public int IRRPrice { get; set; }
        public bool IsFree { get; set; }

        [ForeignKey(nameof(Cheat))]
        public int CheatId { get; set; }
        public virtual Cheat Cheat { get; set; }

        public virtual ICollection<SubscriptionOption> SubscriptionOptions { get; set; }
    }
}
