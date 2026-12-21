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


    public Task<CreateNewDebtResponseDTO> CreateNewDebtAsync(CreateNewDebtRequestDTO NewDebt, int UserID)
    {
        return _debtsRespository.CreateNewDebtAsync(NewDebt, UserID);
    }

}
