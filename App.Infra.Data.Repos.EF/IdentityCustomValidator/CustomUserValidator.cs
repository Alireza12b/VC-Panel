using App.Domain.Core.Users.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Infra.Data.Repos.EF.IdentityCustomValidator
{
    public class CustomUserValidator : IUserValidator<User>
    {
        public Task<IdentityResult> ValidateAsync(UserManager<User> manager, User user)
        {
            if (user.IsRemoved)
            {
                return Task.FromResult(IdentityResult.Success);
            }

            var defaultValidator = new UserValidator<User>();
            return defaultValidator.ValidateAsync(manager, user);
        }
    }
}
