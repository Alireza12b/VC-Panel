using App.Domain.Core.Users.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.StaticData
{
    public class PrivateUserDTO
    {
        public string Password { get; set; }
        public User User { get; set; }
    }
}
