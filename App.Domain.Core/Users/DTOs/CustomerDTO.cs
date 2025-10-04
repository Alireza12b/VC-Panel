using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.DTOs
{
    public class CustomerDTO
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
    }
}
