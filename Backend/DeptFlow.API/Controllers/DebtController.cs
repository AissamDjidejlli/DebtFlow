using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.Debts.Requests;
using DeptFlow.DTOs.Debts.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DeptFlow.API.Controllers
{
    [Route("api/Debts")]
    [ApiController]
    public class DebtController : ControllerBase
    {
        private readonly IDebtServices _debtServices;

        public DebtController(IDebtServices debtServices)
        {
            _debtServices = debtServices;
        }

        [HttpPost]
        [ProducesResponseType(typeof(List<CreateNewDebtResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreateNewDebtResponseDTO>> CreateNewDebtAsync([FromBody] CreateNewDebtRequestDTO NewDebtDTO, [FromQuery] int UserID = 1)
        {

            if (NewDebtDTO is null || NewDebtDTO.CreditorID <= 0 || NewDebtDTO.DebtorID <= 0)
                return BadRequest("Invalid Data");


            var response = await _debtServices.CreateNewDebtAsync(NewDebtDTO, UserID);

            if (response is null)
                return BadRequest("Operation feild");

            return Ok(response);
        }
    }
}
