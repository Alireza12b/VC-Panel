using App.Domain.Core.Products.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.Entities
{
    public class SystemSpecification
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public string? CPUID { get; set; }

        public string? CPUName { get; set; }

        public string? DiskSerialNumber { get; set; }

        public string? OsArch { get; set; }

        public string? ComputerName { get; set; }

        public string? VGAName { get; set; }

        public string? MotherboardSerial { get; set; }

        public virtual Customer Customer { get; set; } = null!;

        public virtual IEnumerable<Subscription> Subscriptions { get; set; }
    }
}
