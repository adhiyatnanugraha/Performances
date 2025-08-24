using BergeBulk.Modules.Auth.Application.Interfaces;
using BergeBulk.Modules.Auth.Application.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace BergeBulk.Modules.Auth
{
    public static class AuthModule
    {
        public static IServiceCollection AddAuthModule(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<IMicrosoftAuthService, MicrosoftAuthService>();


            var clientId = configuration["Authentication:Microsoft:ClientId"];
            var tenantId = configuration["Authentication:Microsoft:TenantId"];

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = $"https://login.microsoftonline.com/{tenantId}/v2.0";
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidAudiences = new[]
                {
                    $"api://{clientId}"
                },
                        ValidIssuers = new[]
                {
                    $"https://login.microsoftonline.com/{tenantId}/v2.0",
                    $"https://sts.windows.net/{tenantId}/"
                }
                    };

                });

            return services;
        }
    }
}

