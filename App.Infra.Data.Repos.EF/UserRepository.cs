using App.Domain.Core.Users.Contracts.Repositories;
using App.Domain.Core.Users.DTOs;
using App.Domain.Core.Users.Entities;
using App.Infra.Data.SqlSer.EF.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace App.Infra.Data.Repos.EF
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly VCDBContext _db;
        private readonly ILogger<UserRepository> _logger;
        private readonly IMemoryCache _memoryCache;

        public UserRepository(UserManager<User> userManager, SignInManager<User> signInManager, VCDBContext db,
            ILogger<UserRepository> logger, IMemoryCache memoryCache)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _db = db;
            _logger = logger;
            _memoryCache = memoryCache;
        }

        public async Task<IdentityResult> Register(UserDTO userDTO, CancellationToken cancellationToken)
        {
            var user = new User()
            {
                Email = userDTO.Email,
                UserName = userDTO.UserName,
                ShowName = userDTO.ShowName,
                ImageFileName = "DefaultPic.png",
                IsActive = true,
                IsRemoved = false,
                Customer = new Customer(),
                //Admin = new Admin() { }
            };

            try
            {
                var result = await _userManager.CreateAsync(user, userDTO.Password);

                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Customer");
                    //await _userManager.AddToRoleAsync(user, "Admin");
                }

                _logger.LogInformation("New Register : User with id : {Id}, username : {Username}, email : {Email} Registered", user.Id, user.UserName, user.Email);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in adding new user {exception}", ex);
            }

            return default;
        }

        public async Task<List<UserDTO>> GetAllUsers(CancellationToken cancellationToken)
        {
            var users = await _db.Users
                .AsNoTracking()
                .Where(s => s.IsRemoved == false)
                .Include(x => x.Customer)
                .ToListAsync(cancellationToken);

            var result = await Task.WhenAll(users.Select(async user =>
            {
                var roles = await _userManager.GetRolesAsync(user);
                return new UserDTO()
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    ShowName = user.ShowName,
                    ImageFileName = user.ImageFileName,
                    IsActive = user.IsActive,
                    IsRemoved = user.IsRemoved,
                    Phone = user.PhoneNumber,
                    Customer = user.Customer,
                    RegisterDate = user.RegisterDate,
                    Roles = [.. roles]
                };
            }));

            return [.. result];
        }

        public async Task<PaginatedUsersDTO> GetPaginatedUsers(int page, int pageSize, CancellationToken cancellationToken, string searchTerm = null)
        {
            var query = _db.Users
                .AsNoTracking()
                .Where(u => u.IsRemoved == false)
                .Include(x => x.Customer)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(u =>
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.UserName, $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.Id.ToString(), $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.Email, $"%{searchTerm}%") ||
                    Microsoft.EntityFrameworkCore.EF.Functions.Like(u.PhoneNumber, $"%{searchTerm}%")
                );
            }

            var totalItems = await query.CountAsync(cancellationToken);

            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var result = new PaginatedUsersDTO
            {
                Users = new List<UserDTO>(),
                CurrentPage = page,
                ItemsPerPage = pageSize,
                TotalItems = totalItems
            };

            foreach (var user in users)
            {
                var userDto = new UserDTO()
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    ShowName = user.ShowName,
                    ImageFileName = user.ImageFileName,
                    IsActive = user.IsActive,
                    IsRemoved = user.IsRemoved,
                    Phone = user.PhoneNumber,
                    Customer = user.Customer,
                    RegisterDate = user.RegisterDate,
                    Roles = new List<string>(),
                };

                foreach (var role in await _userManager.GetRolesAsync(user))
                {
                    userDto.Roles.Add(role);
                }

                result.Users.Add(userDto);
            }

            return result;
        }

        public async Task<UserDTO> GetUserByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var user = await _db.Users.AsNoTracking().Where(x => x.Email == email && x.IsRemoved == false).FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                return null;
            }
            else
            {
                var userDTO = new UserDTO()
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    ShowName = user.ShowName,
                    Phone = user.PhoneNumber,
                    IsActive = user.IsActive,
                    Customer = user.Customer,
                };

                return userDTO;
            }
        }

        public async Task<UserDTO> GetUserByUserNameAsync(string usename, CancellationToken cancellationToken)
        {
            var user = await _db.Users.AsNoTracking().Where(x => x.UserName == usename && x.IsRemoved == false).FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                return null;
            }
            else
            {
                var userDTO = new UserDTO()
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.UserName,
                    Phone = user.PhoneNumber,
                    IsActive = user.IsActive,
                    Customer = user.Customer,
                };

                return userDTO;
            }
        }

        public async Task<UserDTO> GetUserByPhoneAsync(string phone, CancellationToken cancellationToken)
        {
            var user = await _db.Users.AsNoTracking().Where(x => x.PhoneNumber == phone && x.IsRemoved == false).FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                return null;
            }
            else
            {
                var userDTO = new UserDTO()
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.UserName,
                    Phone = user.PhoneNumber,
                    IsActive = user.IsActive,
                    Customer = user.Customer,
                };

                return userDTO;
            }
        }

        public async Task<UserDTO> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken)
        {


            var user = await _db.Users.Where(x => x.Id == userId && x.IsRemoved == false).Include(x => x.Customer).FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                return null;
            }
            else
            {
                var userDto = new UserDTO()
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    Phone = user.PhoneNumber,
                    IsActive = user.IsActive,
                    IsRemoved = user.IsRemoved,
                    ShowName = user.ShowName,
                    ImageFileName = user.ImageFileName,
                    Customer = user.Customer,
                };


                return userDto;

            }
        }

        public async Task<User> GetUseritSelfByIdAsync(Guid userId, CancellationToken cancellationToken)
        {
            var user = await _db.Users.Where(x => x.Id == userId && x.IsRemoved == false).Include(x => x.Customer).FirstOrDefaultAsync(cancellationToken);

            if (user == null)
            {
                return null;
            }
            else
            {
                return user;
            }
        }

        public async Task Update(UserDTO entity, CancellationToken cancellationToken)
        {
            var user = await GetUseritSelfByIdAsync(entity.Id, cancellationToken);
            var oldInfos = user;
            if (user != null)
            {
                user.UserName = entity.UserName;
                user.Email = entity.Email;
                user.PhoneNumber = entity.Phone;
                user.ShowName = entity.ShowName;
                user.ImageFileName = entity.ImageFileName;
                _db.Update(user);

                try
                {
                    await _db.SaveChangesAsync(cancellationToken);
                    _memoryCache.Remove("userCacheKey");
                    _logger.LogInformation("New User Profile Update : User Updated profile from Username : {username}, Email : {email}, Nickname : {nickname}, PhoneNumber : {phoneNumber}, ImageFileName : {imageFileName}" +
                        " too Username : {username}, Email : {email}, Nickname : {nickname}, PhoneNumber : {phoneNumber}, ImageFileName : {imageFileName}"
                        , oldInfos.UserName, oldInfos.Email, oldInfos.ShowName, oldInfos.PhoneNumber, oldInfos.ImageFileName
                        , user.UserName, user.Email, user.ShowName, user.PhoneNumber, user.ImageFileName);
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error in Update User {exception}", ex);
                }

            }
        }

        public async Task<SignInResult> Login(UserDTO userDTO, CancellationToken cancellationToken)
        {
            try
            {
                if (Regex.IsMatch(userDTO.Email, @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$"))
                {

                    var user = await GetUserByEmailAsync(userDTO.Email, cancellationToken);
                    var result = await _signInManager.PasswordSignInAsync(user.UserName, userDTO.Password, userDTO.IsPersistent, true);
                    _logger.LogInformation("New Try to Login : User tried to Login with Email : {email}. RememberMe : {rememberMe}", userDTO.Email, userDTO.IsPersistent);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("New Login : User Logged in with Email : {email}. RememberMe : {rememberMe}", userDTO.Email, userDTO.IsPersistent);
                    }
                    return result;
                }
                else
                {
                    var result = await _signInManager.PasswordSignInAsync(userDTO.UserName, userDTO.Password, userDTO.IsPersistent, true);
                    _logger.LogInformation("New Try to Login : User tried to Login with Username : {username}. RememberMe : {rememberMe}", userDTO.UserName, userDTO.IsPersistent);
                    if (result.Succeeded)
                    {
                        _logger.LogInformation("New Login : User Logged in with Username : {username}. RememberMe : {rememberMe}", userDTO.UserName, userDTO.IsPersistent);
                    }
                    return result;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in Login {exception}", ex);
            }

            return default;
        }

        public async Task<bool> PasswordCheckerAsync(string identifier, string password, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByNameAsync(identifier);

            if (user == null)
            {
                user = await _userManager.FindByEmailAsync(identifier);
            }

            if (user != null)
            {
                return await _userManager.CheckPasswordAsync(user, password);
            }

            return false;
        }

        public async Task ActiveUser(Guid id, CancellationToken cancellationToken)
        {
            var user = await _db.Users.Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            user.IsActive = true;
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeActiveUser(Guid id, CancellationToken cancellationToken)
        {
            var user = await _db.Users.Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            user.IsActive = false;
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteUser(Guid id, CancellationToken cancellationToken)
        {
            var user = await _db.Users.Where(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
            user.IsRemoved = true;
            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
