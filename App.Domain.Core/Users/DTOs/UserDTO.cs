using App.Domain.Core.Users.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.DTOs
{
    public class UserDTO
    {
        public Guid Id { get; set; }
        public string? UserName { get; set; } = null!;
        public string? ShowName { get; set; }
        public string? Phone { get; set; } = null!;
        public string? Email { get; set; } = string.Empty;
        public string? Password { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsRemoved { get; set; }
        public bool IsPersistent { get; set; }
        public string? ImageFileName { get; set; }
        public DateTime RegisterDate { get; set; }
        public List<string>? Roles { get; set; }
        public Customer? Customer { get; set; }
        public SystemSpecification? SystemSpecification { get; set; }
    }
}
