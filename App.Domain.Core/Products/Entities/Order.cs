using App.Domain.Core.Products.Enums;
using App.Domain.Core.Users.Entities;
using Framework.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.Entities
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public string OrderId { get; set; }

        public DateTime CreateDate { get; set; }

        public DateTime UpdateDate { get; set; }

        public PaymentType Type { get; set; }

        public PaymentGateway Gateway { get; set; }

        public PaymentStatus Status { get; set; }

        public bool IsVerified { get; set; }

        public float PayAmount { get; set; }

        public string PaymentId { get; set; }

        public string PaymentUrl { get; set; }

        [ForeignKey(nameof(Customer))]
        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public virtual Subscription? Subscription { get; set; }
    }
}
