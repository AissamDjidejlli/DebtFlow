using System.Data;
using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.DAL.Database;
using DeptFlow.DTOs.PaymentMethods.Responses;
using Microsoft.Data.SqlClient;

namespace DeptFlow.DL.Repositories.PaymentMethods;

public class PaymentMethodsRepository : IPaymentMethodsRepository
{
    private readonly DBConnectionFactory _connectionFactory;

    public PaymentMethodsRepository(DBConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }


    public async Task<List<PaymentMethodsResponseDTO>> GetPaymentMethodsAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand("[dbo].[usp_GetPaymentMethods]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };


        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        List<PaymentMethodsResponseDTO> paymentMethodsList = new();

        while (await reader.ReadAsync())
        {
            paymentMethodsList.Add(new PaymentMethodsResponseDTO(
                reader.GetInt32(reader.GetOrdinal("PaymentMethodID")),
                reader.GetString(reader.GetOrdinal("MethodName"))
           ));
        }

        return paymentMethodsList;
    }
}
