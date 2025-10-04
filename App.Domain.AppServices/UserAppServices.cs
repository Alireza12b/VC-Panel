using App.Domain.Core.Users.Contracts.AppServices;
using App.Domain.Core.Users.Contracts.Services;
using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using Framework.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.AppServices
{
    public class UserAppServices : IUserAppServices
    {
        private readonly IUserServices _userServices;

        public UserAppServices(IUserServices userServices)
        {
            _userServices = userServices;
        }

        public async Task<UserManagerResponse> Register(UserDTO userDTO, CancellationToken cancellationToken)
        {
            if (userDTO == null)
            {
                throw new NullReferenceException("Register model is null");
            }

            return await _userServices.Register(userDTO, cancellationToken);
        }

        public async Task<UserManagerResponse> Login(UserDTO userDTO, CancellationToken cancellationToken)
        {
            return await _userServices.Login(userDTO, cancellationToken);
        }

        public async Task<bool> IsUserExistByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var result = await _userServices.GetUserByEmailAsync(email, cancellationToken);

            if (result != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> IsUserExistByUserNameAsync(string usename, CancellationToken cancellationToken)
        {
            var result = await _userServices.GetUserByUserNameAsync(usename, cancellationToken);

            if (result != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<UserManagerResponse> LoginWebsite(UserDTO userDTO, CancellationToken cancellationToken)
        {
            if (userDTO == null)
            {
                throw new NullReferenceException("Login model is null");
            }

            return await _userServices.LoginWebsite(userDTO, cancellationToken);
        }

        public async Task<UserManagerResponse> Update(UserDTO entity, CancellationToken cancellationToken)
        {
            if (entity == null)
            {
                throw new NullReferenceException("update model is null");
            }

            return await _userServices.Update(entity, cancellationToken);
        }

        public async Task<bool> IsUserExistByPhoneAsync(string phone, CancellationToken cancellationToken)
        {
            var result = await _userServices.GetUserByPhoneAsync(phone, cancellationToken);

            if (result != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<UserDTO> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _userServices.GetUserByIdAsync(userId, cancellationToken);
        }
    }
}
