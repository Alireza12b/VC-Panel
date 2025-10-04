using App.Domain.Core.Users.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.StaticData
{
    public class AdminData
    {
        public static List<PrivateUserDTO> GetAdmins()
        {
            return
            [
                new PrivateUserDTO()
                {
                    Password = "agGWE@@46547",
                    User = new User()
                    {
                        Id = Guid.NewGuid(),
                        ImageFileName = "DefaultPic.png",
                        IsActive = true,
                        UserName = "Alireza12b",
                        Email = "alirezabagheri12b@gmail.com",
                        RegisterDate = DateTime.Now,
                        SecurityStamp = string.Empty,
                        NormalizedUserName = "ALIREZA12B",
                        NormalizedEmail = "ALIREZABAGHERI12B@GMAIL.COM",
                        EmailConfirmed = true,
                        ShowName = "Alireza"
                    }
                },
                new PrivateUserDTO()
                {
                    Password = "agGWE@@46547",
                    User = new User()
                    {
                        Id = Guid.NewGuid(),
                        ImageFileName = "DefaultPic.png",
                        IsActive = true,
                        UserName = "Arman2122",
                        Email = "arman.seyri@gmail.com",
                        RegisterDate = DateTime.Now,
                        SecurityStamp = string.Empty,
                        NormalizedUserName = "ARMAN2122",
                        NormalizedEmail = "ARMAN.SEYRI@GMAIL.COM",
                        EmailConfirmed = true,
                        ShowName = "Arman"
                    }
                },
            ];
        }
    }
}
