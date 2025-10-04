using App.Domain.Core.Users.Contracts.Repositories;
using App.Domain.Core.Users.Contracts.Services;
using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using Framework.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using Microsoft.IdentityModel.Tokens;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Text.RegularExpressions;

namespace App.Domain.Services
{
    public class UserServices : IUserServices
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserServices(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<UserManagerResponse> Register(UserDTO userDTO, CancellationToken cancellationToken)
        {
            if (userDTO.UserName.Length > 32)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "● نام کاربری بیشتر از 32 کارکتر میباشد",
                    MessageEn = "● Username is more than 32 characters"
                };
            }

            if (userDTO.ShowName.Length > 32)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "● نام نمایشی بیشتر از 32 کارکتر میباشد",
                    MessageEn = "● Nickname is more than 32 characters"
                };
            }

            if (await _userRepository.GetUserByEmailAsync(userDTO.Email, cancellationToken) != null
                && await _userRepository.GetUserByUserNameAsync(userDTO.UserName, cancellationToken) != null)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "● این ایمیل و نام کاربری قبلا ثبت شده اند",
                    MessageEn = "● This Email and Username has already taken",
                };
            }

            if (await _userRepository.GetUserByEmailAsync(userDTO.Email, cancellationToken) != null)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "● این ایمیل قبلا ثبت شده است",
                    MessageEn = "● This Email has already taken",
                };
            }

            if (await _userRepository.GetUserByUserNameAsync(userDTO.UserName, cancellationToken) != null)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "● این نام کاربری قبلا ثبت شده است",
                    MessageEn = "● This Username has already taken",
                };
            }


            if (userDTO.Password.Length > 32)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "● پسورد بیشتر از 32 کارکتر میباشد",
                    MessageEn = "● Password is more than 32 character",
                };
            }

            var result = await _userRepository.Register(userDTO, cancellationToken);

            if (result.Succeeded)
            {
                return new UserManagerResponse
                {
                    IsSuccess = true,
                    MessageEn = "User created successfully",
                };
            }
            else
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "خطایی در ایجاد اکانت اتفاق افتاد",
                    MessageEn = "Error occurred while creating the account",
                };
            }
        }

        public async Task<UserManagerResponse> LoginWebsite(UserDTO userDTO, CancellationToken cancellationToken)
        {
            UserDTO userResult;


            if (Regex.IsMatch(userDTO.Email, @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$"))
            {
                userResult = await _userRepository.GetUserByEmailAsync(userDTO.Email, cancellationToken);
                if (userResult == null)
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = false,
                        MessageFa = "اطلاعات وارد شده اشتباه میباشد",
                        MessageEn = "Your credentials are incorrect"
                    };
                }
            }
            else
            {
                userResult = await _userRepository.GetUserByUserNameAsync(userDTO.UserName, cancellationToken);
                if (userResult == null)
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = false,
                        MessageFa = "اطلاعات وارد شده اشتباه میباشد",
                        MessageEn = "Your credentials are incorrect"
                    };
                }
            }

            if (userResult.IsActive)
            {
                if ((await _userRepository.Login(userDTO, cancellationToken)).Succeeded)
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = true,
                        MessageEn = "login succeed"
                    };
                }
                else if ((await _userRepository.Login(userDTO, cancellationToken)).IsLockedOut)
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = false,
                        MessageFa = "اکانت شما به دلیل تلاش ناموفق بیش از حد برای 5 دقیق قفل شد لطفا بعدا تلاش کنید",
                        MessageEn = "Your account has been locked due to too many failed attempts for 5 minutes. Please check back later"
                    };
                }
                else
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = false,
                        MessageFa = "اطلاعات وارد شده اشتباه میباشد",
                        MessageEn = "Your credentials are incorrect"
                    };
                }
            }
            else
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "این اکانت غیرفعال شده است",
                    MessageEn = "This account has been deactivated"
                };
            }
        }

        public async Task<UserManagerResponse> Login(UserDTO userDTO, CancellationToken cancellationToken)
        {
            var userResult = await _userRepository.GetUserByEmailAsync(userDTO.Email, cancellationToken);
            if (userResult == null)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "اطلاعات وارد شده اشتباه میباشد",
                    MessageEn = "Your credentials are incorrect"
                };
            }
            var passwordResult = await _userRepository.PasswordCheckerAsync(userDTO.Email, userDTO.Password, cancellationToken);
            if (!passwordResult)
            {
                return new UserManagerResponse
                {
                    IsSuccess = false,
                    MessageFa = "نام کاربری یا کلمه عبور اشتباه میباشد",
                    MessageEn = "Your credentials are incorrect"
                };
            }

            var claims = new[]
            {
                new Claim("Email", userDTO.Email),
                new Claim(ClaimTypes.NameIdentifier, userResult.Id.ToString()),
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["AuthSettings:Key"]));

            var token = new JwtSecurityToken(
                issuer: _configuration["AuthSettings:Issuer"],
                audience: _configuration["AuthSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(30),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            string tokenAsString = new JwtSecurityTokenHandler().WriteToken(token);

            return new UserManagerResponse
            {
                IsSuccess = true,
                MessageFa = tokenAsString,
                MessageEn = tokenAsString,
                ExpireDate = token.ValidTo
            };
        }

        public async Task<UserDTO> GetUserByEmailAsync(string email, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUserByEmailAsync(email, cancellationToken);
        }

        public async Task<UserDTO> GetUserByUserNameAsync(string usename, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUserByUserNameAsync(usename, cancellationToken);
        }

        public async Task<UserManagerResponse> Update(UserDTO entity, CancellationToken cancellationToken)
        {
            if ((await _userRepository.GetUserByIdAsync(entity.Id, cancellationToken)).Email != entity.Email)
            {
                if (await _userRepository.GetUserByEmailAsync(entity.Email, cancellationToken) != null)
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = false,
                        MessageFa = "● این ایمیل قبلا ثبت شده است",
                        MessageEn = "● This Email has already taken"
                    };
                }
            }

            if ((await _userRepository.GetUserByIdAsync(entity.Id, cancellationToken)).UserName != entity.UserName)
            {
                if (await _userRepository.GetUserByUserNameAsync(entity.UserName, cancellationToken) != null)
                {
                    return new UserManagerResponse
                    {
                        IsSuccess = false,
                        MessageFa = "● این نام کاربری قبلا ثبت شده است",
                        MessageEn = "● This Username has already taken",
                    };
                }
            }

            //if (entity.Phone != null && !Regex.IsMatch(entity.Phone, @"09(1[0-9]|3[1-9]|2[1-9])-?[0-9]{3}-?[0-9]{4}"))
            //{
            //    return new UserManagerResponse
            //    {
            //        IsSuccess = false,
            //        MessageFa = "● شماره وارد شده صحیح نمیباشد",
            //    };
            //}
            //if ((await _userRepository.GetUserByIdAsync(entity.Id, cancellationToken)).Phone != entity.Phone)
            //{
            //    if (await _userRepository.GetUserByPhoneAsync(entity.Phone, cancellationToken) != null)
            //    {
            //        return new UserManagerResponse
            //        {
            //            IsSuccess = false,
            //            MessageFa = "● این شماره قبلا ثبت شده است",
            //        };
            //    }
            //}

            await _userRepository.Update(entity, cancellationToken);
            return new UserManagerResponse
            {
                IsSuccess = true,
                MessageFa = "● ویرایش با موفقیت انجام شد",
                MessageEn = "● Account updated successfully"
            };
        }

        public async Task<UserDTO> GetUserByPhoneAsync(string phone, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUserByPhoneAsync(phone, cancellationToken);
        }

        public async Task<UserDTO> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            return await _userRepository.GetUserByIdAsync(userId, cancellationToken);
        }

        public async Task<List<UserDTO>> GetAllUsers(CancellationToken cancellationToken)
        {
            return await _userRepository.GetAllUsers(cancellationToken);
        }

        public async Task ActiveUser(Guid id, CancellationToken cancellationToken)
        {
            await _userRepository.ActiveUser(id, cancellationToken);
        }

        public async Task DeActiveUser(Guid id, CancellationToken cancellationToken)
        {
            await _userRepository.DeActiveUser(id, cancellationToken);
        }

        public async Task DeleteUser(Guid id, CancellationToken cancellationToken)
        {
            await _userRepository.DeleteUser(id, cancellationToken);
        }

        public async Task<PaginatedUsersDTO> GetPaginatedUsers(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null)
        {
            return await _userRepository.GetPaginatedUsers(page, pageSize, cancellationToken, searchTerm);
        }
    }
}
