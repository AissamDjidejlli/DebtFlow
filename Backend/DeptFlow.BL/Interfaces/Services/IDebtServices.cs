using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;

namespace DeptFlow.BL.Interfaces.Services;

public interface IDebtServices
{
    Task<CreateNewDebtResponseDTO> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebt, int UserID);
}
