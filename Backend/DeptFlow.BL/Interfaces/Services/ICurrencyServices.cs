using DeptFlow.DTOs.Currencies.Responses;

namespace DeptFlow.BL.Interfaces.Services;

public interface ICurrencyServices
{
    Task<List<CurrenciesResponseDTO>> GetCurrenciesAsync();
}
