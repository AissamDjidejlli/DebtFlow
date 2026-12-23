using DebtFlow.Shared.Results;
using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;

namespace DeptFlow.BL.Services;

public class DebtServices : IDebtServices
{
    private readonly IDebtsRespository _debtsRespository;

    public DebtServices(IDebtsRespository debtsRespository)
    {
        _debtsRespository = debtsRespository;
    }


    public Task<Result<CreateNewDebtResponseDTO>> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebt, int UserID)
    {

        if (NewDebt is null || NewDebt.CreditorID <= 0 || NewDebt.DebtorID <= 0 || NewDebt.TotalAmount < 0)
        {
            return Task.FromResult(
                Result<CreateNewDebtResponseDTO>.Failure(
                    new Error(
                        "INVALID_DEBT_DATA",
                        "The provided debt data is invalid."
                    )
                )
            );
        }

        return _debtsRespository.CreateNewDebtAsync(NewDebt, UserID);
    }


    public Task<Result<List<DebtsResponseDTO>>> GetAllDebtAsync()
    {
        return _debtsRespository.GetAllDebtAsync();
    }


    public Task<Result<DebtsResponseDTO>> GetDebtByIDAsync(int DebtID)
    {
        if (DebtID <= 0)
        {
            return Task.FromResult(
                Result<DebtsResponseDTO>.Failure(
                    new Error(
                        "INVALID_DEBT_DATA",
                        "DebtID must be greater than 0."
                    )
                )
            );
        }


        return _debtsRespository.GetDebtByIDAsync(DebtID);
    }


    public async Task<Result<DebtsResponseDTO>> UpdateDebtAsync(
    UpdateDebtRequestDTO request)
    {

        if (request.DebtID <= 0)
        {
            return Result<DebtsResponseDTO>.Failure(
                new Error(
                    "INVALID_DEBT_ID",
                    "DebtID must be greater than 0."
                )
            );
        }


        return await _debtsRespository.UpdateDebtAsync(request);
    }
}
