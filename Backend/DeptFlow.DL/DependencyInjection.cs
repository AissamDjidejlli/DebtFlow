using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.DAL.Database;
using DeptFlow.DL.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DeptFlow.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services)
    {
        services.AddScoped<IPartyRepository, PartyRepository>();
        services.AddScoped<DBConnectionFactory>();

        return services;
    }
}
