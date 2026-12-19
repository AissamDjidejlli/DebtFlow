using System.Data;
using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.DAL.Database;
using DeptFlow.DTOs.Currencies.Responses;
using Microsoft.Data.SqlClient;

namespace DeptFlow.DL.Repositories.Currencies;

public class CurrenciesRepository:ICurrencyRepository
{
    private readonly DBConnectionFactory _connectionFactory;

    public CurrenciesRepository(DBConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<CurrenciesResponseDTO>> GetCurrenciesAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand("[dbo].[usp_Currencies]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };


        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        List<CurrenciesResponseDTO> currenciesList = new();

        while (await reader.ReadAsync())
        {
            currenciesList.Add(new CurrenciesResponseDTO(
                reader.GetInt32(reader.GetOrdinal("CurrencyID")),
                reader.GetString(reader.GetOrdinal("CurrencyName")),
                reader.GetString(reader.GetOrdinal("CurrencyCode")),
                reader.GetString(reader.GetOrdinal("CurrencySymbol")),
                reader.GetByte(reader.GetOrdinal("DecimalPlaces"))
           ));
        }

        return currenciesList;
    }
}
