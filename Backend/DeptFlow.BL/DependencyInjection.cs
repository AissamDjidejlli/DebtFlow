using DeptFlow.BL.Interfaces.Services;
using DeptFlow.BL.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DeptFlow.BL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusiness(this IServiceCollection services)
    {
        services.AddScoped<IPartyServices, PartyServices>();
        services.AddScoped<ICurrencyServices, CurrencyServices>();
        services.AddScoped<IPaymentMethodsServices, PaymentMethodsServices>();
        services.AddScoped<IDebtServices, DebtServices>();
        return services;
    }
}
