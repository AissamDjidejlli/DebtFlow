using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.PaymentMethods.Responses;

namespace DeptFlow.BL.Services;

public class PaymentMethodsServices : IPaymentMethodsServices
{
    private readonly IPaymentMethodsRepository _PaymentMethodsRepository;

    public PaymentMethodsServices(IPaymentMethodsRepository paymentMethodsRepository)
    {
        _PaymentMethodsRepository = paymentMethodsRepository;
    }
    public Task<List<PaymentMethodsResponseDTO>> GetPaymentMethodsAsync()
    {
        return _PaymentMethodsRepository.GetPaymentMethodsAsync();
    }
}
