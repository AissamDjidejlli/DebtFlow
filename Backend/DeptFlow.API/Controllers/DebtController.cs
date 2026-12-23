using DebtFlow.Shared.Results;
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
        [ProducesResponseType(typeof(CreateNewDebtResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CreateNewDebtResponseDTO>> CreateNewDebtAsync(
        [FromBody] CreateNewDebtRequestDTO NewDebtDTO,
        [FromQuery] int UserID = 1)
        {

            var response = await _debtServices.CreateNewDebtAsync(NewDebtDTO, UserID);


            if (!response.IsSuccess)
            {
                return response.Error.Code switch
                {
                    "INVALID_DEBT_DATA" => BadRequest(response.Error),
                    "DUPLICATE_DEBT" => Conflict(response.Error),
                    _ => StatusCode(500, new Error(
                   "INTERNAL_ERROR",
                "An unexpected error occurred."))
                };
            }
            return Ok(response.Value);
        }


        [HttpGet]
        [ProducesResponseType(typeof(List<DebtsResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<DebtsResponseDTO>>> GetAllDebtAsync()
        {

            var response = await _debtServices.GetAllDebtAsync();

            return Ok(response.Value);
        }


        [HttpGet("{ID:int}")]
        [ProducesResponseType(typeof(DebtsResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<DebtsResponseDTO>> GetDebtByIDAsync(
        [FromRoute] int ID)
        {
            var response = await _debtServices.GetDebtByIDAsync(ID);

            if (!response.IsSuccess)
            {
                return response.Error.Code switch
                {
                    "INVALID_DEBT_ID" => BadRequest(response.Error),
                    "DEBT_NOT_FOUND" => NotFound(response.Error),

                    _ => StatusCode(500, new Error(
                        "INTERNAL_ERROR",
                        "An unexpected error occurred."))
                };
            }

            return Ok(response.Value);
        }


        [HttpPut]
        [ProducesResponseType(typeof(DebtsResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Error), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Error), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateDebtAsync(UpdateDebtRequestDTO request)
        {
            var response = await _debtServices.UpdateDebtAsync(request);

            if (!response.IsSuccess)
            {
                return response.Error!.Code switch
                {
                    "INVALID_DEBT_ID" => BadRequest(response.Error),

                    _ => StatusCode(
                        StatusCodes.Status500InternalServerError,
                        response.Error
                    )
                };
            }

            return Ok(response.Value);
        }
    }
}
