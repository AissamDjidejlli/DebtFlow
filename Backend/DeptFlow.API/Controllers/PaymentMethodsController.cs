using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.PaymentMethods.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DeptFlow.API.Controllers
{
    [Route("api/PaymentMethods")]
    [ApiController]
    public class PaymentMethodsController : ControllerBase
    {
        private readonly IPaymentMethodsServices _PaymentMethodsServices;

        public PaymentMethodsController(IPaymentMethodsServices paymentMethodsServices)
        {
            _PaymentMethodsServices = paymentMethodsServices;
        }

        [HttpGet]

        [ProducesResponseType(typeof(List<PaymentMethodsResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<PaymentMethodsResponseDTO>>> GetPaymentMethodsAsync()
        {
            var Response = await _PaymentMethodsServices.GetPaymentMethodsAsync();

            return Ok(Response);
        }
    }
}
