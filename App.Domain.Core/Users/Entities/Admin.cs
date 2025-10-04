using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.Entities
{
    public class Admin
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }

        public virtual User User { get; set; } = null!;
    }
}
