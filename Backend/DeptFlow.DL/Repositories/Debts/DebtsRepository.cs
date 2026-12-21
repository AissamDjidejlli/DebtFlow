using System.Data;
using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.DAL.Database;
using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;
using Microsoft.Data.SqlClient;

namespace DeptFlow.DL.Repositories.Debts;

public class DebtsRepository : IDebtsRespository
{
    private readonly DBConnectionFactory _connectionFactory;

    public DebtsRepository(DBConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    public async Task<CreateNewDebtResponseDTO> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebtDTO, int UserID)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand("[dbo].[usp_CreateNewDebt]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@Creditor", SqlDbType.Int).Value = NewDebtDTO.CreditorID;
        command.Parameters.Add("@DebtorID", SqlDbType.Int).Value = NewDebtDTO.DebtorID;
        command.Parameters.Add("@TotalAmount", SqlDbType.Decimal).Value = NewDebtDTO.TotalAmount;
        command.Parameters.Add("@Note", SqlDbType.NVarChar, 1000).Value = NewDebtDTO.Note ?? (object)DBNull.Value;
        command.Parameters.Add("@DueDate", SqlDbType.Date).Value = NewDebtDTO.DueDate ?? (object)DBNull.Value;
        command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = UserID;
        command.Parameters.Add("@CurrencyID", SqlDbType.Int).Value = NewDebtDTO.CurrencyID;


        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();


        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                "CreateNewDebt stored procedure did not return a result."
            );
        }

        return new CreateNewDebtResponseDTO(
             reader.GetInt32(reader.GetOrdinal("DebtID")),
             reader.GetString(reader.GetOrdinal("Creditor")),
             reader.GetString(reader.GetOrdinal("Debtor")),
             reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
             reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
             reader.IsDBNull(reader.GetOrdinal("DueDate")) ? null : DateOnly.FromDateTime(reader.GetDateTime(reader.GetOrdinal("DueDate"))),
             reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
             reader.GetString(reader.GetOrdinal("DebtStatus")),
             reader.GetString(reader.GetOrdinal("CreatedByUser")),
             reader.GetString(reader.GetOrdinal("CurrencyCode"))
        );
    }
}
