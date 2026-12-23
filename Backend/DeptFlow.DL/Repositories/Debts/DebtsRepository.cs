using System.Data;
using DebtFlow.Shared.Results;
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
    public async Task<Result<CreateNewDebtResponseDTO>> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebtDTO, int UserID)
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

        await reader.ReadAsync();

        return Result<CreateNewDebtResponseDTO>.Success(
             new CreateNewDebtResponseDTO(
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
        ));
    }

    public async Task<Result<List<DebtsResponseDTO>>> GetAllDebtAsync()
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand("[dbo].[usp_GetAllDebts]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        int debtIdOrdinal = reader.GetOrdinal("DebtID");
        int creditorOrdinal = reader.GetOrdinal("Creditor");
        int debtorOrdinal = reader.GetOrdinal("Debtor");
        int totalAmountOrdinal = reader.GetOrdinal("TotalAmount");
        int createdAtOrdinal = reader.GetOrdinal("CreatedAt");
        int dueDateOrdinal = reader.GetOrdinal("DueDate");
        int notesOrdinal = reader.GetOrdinal("Notes");
        int debtStatusOrdinal = reader.GetOrdinal("DebtStatus");
        int createdByUserOrdinal = reader.GetOrdinal("CreatedByUser");
        int currencyCodeOrdinal = reader.GetOrdinal("CurrencyCode");

        List<DebtsResponseDTO> DebtsList = new();

        while (await reader.ReadAsync())
        {
            DebtsList.Add(new DebtsResponseDTO(
                reader.GetInt32(debtIdOrdinal),
                reader.GetString(creditorOrdinal),
                reader.GetString(debtorOrdinal),
                reader.GetDecimal(totalAmountOrdinal),
                reader.GetDateTime(createdAtOrdinal),
                reader.IsDBNull(dueDateOrdinal)
                    ? null
                    : DateOnly.FromDateTime(reader.GetDateTime(dueDateOrdinal)),
                reader.IsDBNull(notesOrdinal)
                    ? null
                    : reader.GetString(notesOrdinal),
                reader.GetString(debtStatusOrdinal),
                reader.GetString(createdByUserOrdinal),
                reader.GetString(currencyCodeOrdinal)
            ));
        }

        return Result<List<DebtsResponseDTO>>.Success(DebtsList);
    }


    public async Task<Result<DebtsResponseDTO>> GetDebtByIDAsync(int DebtID)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand("[dbo].[usp_GetDebtByID]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@DebtID", SqlDbType.Int).Value = DebtID;

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        await reader.ReadAsync();

        int debtIdOrdinal = reader.GetOrdinal("DebtID");
        int creditorOrdinal = reader.GetOrdinal("Creditor");
        int debtorOrdinal = reader.GetOrdinal("Debtor");
        int totalAmountOrdinal = reader.GetOrdinal("TotalAmount");
        int createdAtOrdinal = reader.GetOrdinal("CreatedAt");
        int dueDateOrdinal = reader.GetOrdinal("DueDate");
        int notesOrdinal = reader.GetOrdinal("Notes");
        int debtStatusOrdinal = reader.GetOrdinal("DebtStatus");
        int createdByUserOrdinal = reader.GetOrdinal("CreatedByUser");
        int currencyCodeOrdinal = reader.GetOrdinal("CurrencyCode");

        return Result<DebtsResponseDTO>.Success(new DebtsResponseDTO(
                reader.GetInt32(debtIdOrdinal),
                reader.GetString(creditorOrdinal),
                reader.GetString(debtorOrdinal),
                reader.GetDecimal(totalAmountOrdinal),
                reader.GetDateTime(createdAtOrdinal),
                reader.IsDBNull(dueDateOrdinal)
                    ? null
                    : DateOnly.FromDateTime(reader.GetDateTime(dueDateOrdinal)),
                reader.IsDBNull(notesOrdinal)
                    ? null
                    : reader.GetString(notesOrdinal),
                reader.GetString(debtStatusOrdinal),
                reader.GetString(createdByUserOrdinal),
                reader.GetString(currencyCodeOrdinal)));
    }



    public async Task<Result<DebtsResponseDTO>> UpdateDebtAsync(UpdateDebtRequestDTO request)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand("[dbo].[usp_UpdateDebt]", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@DebtID", SqlDbType.Int).Value = request.DebtID;
        command.Parameters.Add("@DueDate", SqlDbType.Date).Value = (object?)request.DueDate ?? DBNull.Value;
        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = (object?)request.Notes ?? DBNull.Value;

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        int debtIdOrdinal = reader.GetOrdinal("DebtID");
        int creditorOrdinal = reader.GetOrdinal("Creditor");
        int debtorOrdinal = reader.GetOrdinal("Debtor");
        int totalAmountOrdinal = reader.GetOrdinal("TotalAmount");
        int createdAtOrdinal = reader.GetOrdinal("CreatedAt");
        int dueDateOrdinal = reader.GetOrdinal("DueDate");
        int notesOrdinal = reader.GetOrdinal("Notes");
        int debtStatusOrdinal = reader.GetOrdinal("DebtStatus");
        int createdByUserOrdinal = reader.GetOrdinal("CreatedByUser");
        int currencyCodeOrdinal = reader.GetOrdinal("CurrencyCode");

        if (!await reader.ReadAsync())
        {
            return Result<DebtsResponseDTO>.Failure(
                new Error(
                    "UPDATE_FAILED",
                    "The debt update operation failed."
                )
            );
        }

        var debt = new DebtsResponseDTO(
            reader.GetInt32(debtIdOrdinal),
            reader.GetString(creditorOrdinal),
            reader.GetString(debtorOrdinal),
            reader.GetDecimal(totalAmountOrdinal),
            reader.GetDateTime(createdAtOrdinal),
            reader.IsDBNull(dueDateOrdinal) ? null : DateOnly.FromDateTime(reader.GetDateTime(dueDateOrdinal)),
            reader.IsDBNull(notesOrdinal) ? null : reader.GetString(notesOrdinal),
            reader.GetString(debtStatusOrdinal),
            reader.GetString(createdByUserOrdinal),
            reader.GetString(currencyCodeOrdinal)
        );

        return Result<DebtsResponseDTO>.Success(debt);
    }


}


