using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace App.Domain.Core.Users.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string? ShowName { get; set; }

        public bool IsActive { get; set; }

        public bool IsRemoved { get; set; }

        public DateTime RegisterDate { get; set; } = DateTime.Now;

        public string? ImageFileName { get; set; }

        public virtual Admin Admin { get; set; } = null!;

        public virtual Customer Customer { get; set; } = null!;
    }
}
