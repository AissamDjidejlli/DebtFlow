using DeptFlow.BL.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DeptFlow.BL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<IPartyServices, PartyServices>();

        return services;
    }
}
