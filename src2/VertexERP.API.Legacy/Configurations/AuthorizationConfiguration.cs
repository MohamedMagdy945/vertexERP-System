using Microsoft.AspNetCore.Authorization;
using VertexERP.API.Infrastructure.Authorization;

namespace VertexERP.API.Configurations;

public static class AuthorizationConfiguration
{
    public static IServiceCollection AddAuthorizationConfiguration(this IServiceCollection services)
    {
        services.AddAuthorization();
        services.AddScoped<IAuthorizationHandler, PermissionHandler>();

        return services;
    }
}
