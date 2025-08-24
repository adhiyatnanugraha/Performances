using BergeBulk.Shared.Database;
using Microsoft.Extensions.DependencyInjection;
namespace BergeBulk.Shared
{
    public static class Shared
    {
        public static IServiceCollection AddShared(this IServiceCollection services)
        {
            // Registrasi service
            services.AddSingleton<IFabricTokenConnection, FabricTokenConnection>();


            return services;
        }
    }
}
