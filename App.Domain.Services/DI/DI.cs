using App.Domain.Core.Blogs.Contracts.Services;
using App.Domain.Core.Products.Contracts.Services;
using App.Domain.Core.Users.Contracts.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.Domain.Services.DI
{
    public static class DI
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IUserServices, UserServices>();
            services.AddScoped<ICheatServices, CheatServices>();
            services.AddScoped<IBlogService, BlogService>();
            return services;
        }
    }
}
