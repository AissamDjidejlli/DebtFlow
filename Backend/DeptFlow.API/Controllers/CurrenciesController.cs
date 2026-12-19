using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.Currencies.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DeptFlow.API.Controllers
{
    [Route("api/Currencies")]
    [ApiController]
    public class CurrenciesController : ControllerBase
    {
        private readonly ICurrencyServices _currencyServices;

        public CurrenciesController(ICurrencyServices currencyServices)
        {
            _currencyServices = currencyServices;
        }

        [HttpGet]

        [ProducesResponseType(typeof(List<CurrenciesResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<CurrenciesResponseDTO>>> GetCurrenciesAsync()
        {
            var Response = await _currencyServices.GetCurrenciesAsync();

            return Ok(Response);
        }
    }
}
