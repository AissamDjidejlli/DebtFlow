using DeptFlow.DTOs.PaymentMethods.Responses;

namespace DeptFlow.BL.Interfaces.Services;

public interface IPaymentMethodsServices
{
    Task<List<PaymentMethodsResponseDTO>> GetPaymentMethodsAsync();
}
