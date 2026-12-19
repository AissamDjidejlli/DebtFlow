using DeptFlow.DTOs.PaymentMethods.Responses;

namespace DeptFlow.BL.Interfaces.Repositories;

public interface IPaymentMethodsRepository
{
    Task<List<PaymentMethodsResponseDTO>> GetPaymentMethodsAsync();
}
