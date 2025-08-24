using BergeBulk.Modules.Vessel.Application.Interfaces;
using BergeBulk.Modules.Vessel.Application.Services;
using BergeBulk.Modules.Vessel.Domain.Interfaces;
using BergeBulk.Modules.Vessel.Infrastructur.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace BergeBulk.Modules.Vessel
{
    public static class VesselModule
    {
        public static IServiceCollection AddVesselModule(this IServiceCollection services)
        {
            // Registrasi service
            services.AddScoped<IVesselService, VesselService>();
            services.AddScoped<IVesselRepository, VesselRepository>();
            services.AddScoped<IStackedVesselService, StackedVesselService>();
            services.AddScoped<IStackedRepostiory, StackedRepository>();

            return services;
        }
    }
}
