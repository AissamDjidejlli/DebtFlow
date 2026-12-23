using DebtFlow.Shared.Results;
using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;

namespace DeptFlow.BL.Interfaces.Services;

public interface IDebtServices
{
    Task<Result<CreateNewDebtResponseDTO>> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebt, int UserID);

    Task<Result<List<DebtsResponseDTO>>> GetAllDebtAsync();

    Task<Result<DebtsResponseDTO>> GetDebtByIDAsync(int DebtID);

    Task<Result<DebtsResponseDTO>> UpdateDebtAsync(UpdateDebtRequestDTO request);
}
