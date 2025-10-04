using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.Contracts.Repositories
{
    public interface IUserRepository
    {
        Task<IdentityResult> Register(UserDTO userDTO, CancellationToken cancellationToken);
        Task<SignInResult> Login(UserDTO userDTO, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByUserNameAsync(string usename, CancellationToken cancellationToken);
        Task<bool> PasswordCheckerAsync(string email, string password, CancellationToken cancellationToken);
        Task Update(UserDTO entity, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByPhoneAsync(string phone, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
        Task<List<UserDTO>> GetAllUsers(CancellationToken cancellationToken);
        Task ActiveUser(Guid id, CancellationToken cancellationToken);
        Task DeActiveUser(Guid id, CancellationToken cancellationToken);
        Task DeleteUser(Guid id, CancellationToken cancellationToken);
        Task<PaginatedUsersDTO> GetPaginatedUsers(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null);
    }
}
