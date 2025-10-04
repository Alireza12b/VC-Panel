using App.Domain.Core.Products.Entities;
using App.Domain.Core.Products.Enums;
using App.Domain.Core.Users.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Products.DTOs
{
    public class OrderDTO
    {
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

        public Customer Customer { get; set; }

        public Subscription? Subscription { get; set; }
    }
}
