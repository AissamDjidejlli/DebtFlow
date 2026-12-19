using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.DAL.Database;
using DeptFlow.DL.Repositories;
using DeptFlow.DL.Repositories.Currencies;
using Microsoft.Extensions.DependencyInjection;

namespace DeptFlow.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services)
    {
        services.AddScoped<IPartyRepository, PartyRepository>();
        services.AddScoped<ICurrencyRepository, CurrenciesRepository>();
        services.AddScoped<DBConnectionFactory>();

        return services;
    }
}
