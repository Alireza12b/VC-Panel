using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using Framework.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Core.Users.Contracts.Services
{
    public interface IUserServices
    {
        Task<UserManagerResponse> Register(UserDTO userDTO, CancellationToken cancellationToken);
        Task<UserManagerResponse> Login(UserDTO userDTO, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByEmailAsync(string email, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByUserNameAsync(string usename, CancellationToken cancellationToken);
        Task<UserManagerResponse> LoginWebsite(UserDTO userDTO, CancellationToken cancellationToken);
        Task<UserManagerResponse> Update(UserDTO entity, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByPhoneAsync(string phone, CancellationToken cancellationToken);
        Task<UserDTO> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken);
        Task<List<UserDTO>> GetAllUsers(CancellationToken cancellationToken);
        Task ActiveUser(Guid id, CancellationToken cancellationToken);
        Task DeActiveUser(Guid id, CancellationToken cancellationToken);
        Task DeleteUser(Guid id, CancellationToken cancellationToken);
        Task<PaginatedUsersDTO> GetPaginatedUsers(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null);
    }
}
