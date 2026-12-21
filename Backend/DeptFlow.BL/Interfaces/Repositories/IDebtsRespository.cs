using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;

namespace DeptFlow.BL.Interfaces.Repositories;

public interface IDebtsRespository
{
    Task<CreateNewDebtResponseDTO> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebt, int UserID);
}
