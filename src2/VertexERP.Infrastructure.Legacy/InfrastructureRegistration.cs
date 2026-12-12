using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VertexERP.Application.Common.Abstractions.Cache;
using VertexERP.Application.Common.Abstractions.Http;
using VertexERP.Application.Common.Abstractions.Identity;
using VertexERP.Application.Common.Abstractions.Notifications;
using VertexERP.Application.Common.Abstractions.Persistence;
using VertexERP.Application.Common.Abstractions.Storage;
using VertexERP.Infrastructure.Common.Extensions;
using VertexERP.Infrastructure.Common.Settings;
using VertexERP.Infrastructure.Persistence;
using VertexERP.Infrastructure.Services.Cache;
using VertexERP.Infrastructure.Services.Http;
using VertexERP.Infrastructure.Services.Identity;
using VertexERP.Infrastructure.Services.Notifications;
using VertexERP.Infrastructure.Services.Storage;
using VertexERP.Infrastructure.SignalR;

namespace VertexERP.Infrastructure;

public static class InfrastructureRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<IAppDbContext, AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services.AddJwtAuthentication(configuration);

        services.Configure<RefreshTokenSettings>(configuration.GetRequiredSection(nameof(RefreshTokenSettings)));
        services.Configure<AccessTokenSettings>(configuration.GetRequiredSection(nameof(AccessTokenSettings)));


        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IRefreshTokenService, RefreshTokenService>();
        services.AddSingleton<IAccessTokenGenerator, AccessTokenGenerator>();

        services.AddSingleton<IClientInfoProvider, ClientInfoProvider>();

        services.AddSingleton<IFileStorage, LocalFileStorage>();


        services.AddMemoryCache();

        services.AddScoped<IUserPermissionCache, MemoryUserPermissionCache>();
        services.AddScoped<IUserPermissionService, UserPermissionService>();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<INotificationService, NotificationService>();

        services.AddScoped<INotificationPublisher, NotificationPublisher>();

        services.AddSignalR();

        services.AddDataSeeders();

        return services;
    }
}