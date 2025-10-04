using App.Domain.Core.Blogs.Contracts.Repositories;
using App.Domain.Core.Products.Contracts.Repositories;
using App.Domain.Core.Users.Contracts.Repositories;
using App.Domain.Core.Users.Entities;
using App.Infra.Data.Repos.EF.IdentityCustomValidator;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using NOWPaymentsAPI;

namespace App.Infra.Data.Repos.EF.DI
{
    public static class DI
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ICheatRepository, CheatRepository>();
            services.AddScoped<IBlogRepository, BlogRepository>();
            services.AddScoped<IUserValidator<User>, CustomUserValidator>();

            services.AddSingleton(new ApiClient("K2E9TJ9-0D54KR4-K1P32K2-5536C6C"));
            return services;
        }
    }
}
