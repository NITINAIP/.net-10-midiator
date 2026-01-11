using Microsoft.Extensions.DependencyInjection;
using top.carservices.Application.Abstractions.Data;
using top.carservices.Application.Common.Context;
using top.carservices.Infrastructure.Context;
using top.carservices.Infrastructure.Data;

namespace top.carservices.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Database
        services.AddScoped<IDbConnectionFactory, DbConnectionFactory>();
        
        // Context
        services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
        
        return services;
    }
}
