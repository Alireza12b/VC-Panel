using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using Framework.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.Contracts.AppServices
{
    public interface IUserAppServices
    {
        Task<UserManagerResponse> Register(UserDTO userDTO, CancellationToken cancellationToken);
        Task<UserManagerResponse> Login(UserDTO userDTO, CancellationToken cancellationToken);
        Task<bool> IsUserExistByEmailAsync(string email, CancellationToken cancellationToken);
        Task<bool> IsUserExistByUserNameAsync(string usename, CancellationToken cancellationToken);
        Task<UserManagerResponse> LoginWebsite(UserDTO userDTO, CancellationToken cancellationToken);
        Task<UserManagerResponse> Update(UserDTO entity, CancellationToken cancellationToken);
        Task<bool> IsUserExistByPhoneAsync(string phone, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);  
    }
}
