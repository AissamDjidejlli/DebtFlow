namespace DeptFlow.DTOs.Currencies.Responses;

public record CurrenciesResponseDTO(
    int CurrencyID,
    string CurrencyName,
    string CurrencyCode,
    string CurrencySymbol,
    byte DecimalPlaces
);

