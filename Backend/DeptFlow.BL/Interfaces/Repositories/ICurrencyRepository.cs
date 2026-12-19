using DeptFlow.DTOs.Currencies.Responses;

namespace DeptFlow.BL.Interfaces.Repositories;

public interface ICurrencyRepository
{
    Task<List<CurrenciesResponseDTO>> GetCurrenciesAsync();
}
