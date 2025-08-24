using BergeBulk.Modules.User.Application.Interfaces;
using BergeBulk.Modules.User.Application.Services;
using BergeBulk.Modules.User.Domain.Interfaces;
using BergeBulk.Modules.User.Infrastructur.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace BergeBulk.Modules.User
{
    public static class UserModule
    {
        public static IServiceCollection AddUserModule(this IServiceCollection services)
        {
            // Registrasi service
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}
