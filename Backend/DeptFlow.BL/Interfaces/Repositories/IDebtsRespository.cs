using DebtFlow.Shared.Results;
using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;

namespace DeptFlow.BL.Interfaces.Repositories;

public interface IDebtsRespository
{
    Task<Result<CreateNewDebtResponseDTO>> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebtDTO, int UserID);

    Task<Result<List<DebtsResponseDTO>>> GetAllDebtAsync();

    Task<Result<DebtsResponseDTO>> GetDebtByIDAsync(int DebtID);

    Task<Result<DebtsResponseDTO>> UpdateDebtAsync(UpdateDebtRequestDTO request);
}
