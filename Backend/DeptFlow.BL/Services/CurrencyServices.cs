using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.Currencies.Responses;

namespace DeptFlow.BL.Services;

public class CurrencyServices : ICurrencyServices
{
    private readonly ICurrencyRepository _currencyRepository;

    public CurrencyServices(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }
    public Task<List<CurrenciesResponseDTO>> GetCurrenciesAsync()
    {
        return _currencyRepository.GetCurrenciesAsync();
    }

}
