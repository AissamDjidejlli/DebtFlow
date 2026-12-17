using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.Common;
using DeptFlow.DTOs.Parties.Requests;
using DeptFlow.DTOs.Parties.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DeptFlow.API.Controllers
{

    [ApiController]
    [Route("api/Parties")]
    public class PartiesController : ControllerBase
    {
        private readonly IPartyServices _PartyServices;

        public PartiesController(IPartyServices PartyServices)
        {
            _PartyServices = PartyServices;
        }

        [HttpPost()]
        [ProducesResponseType(typeof(FindPartyResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<FindPartyResponseDTO>> AddPartyAsync([FromBody] AddPartyRequestDTO NewParty)
        {
            if (NewParty is null || string.IsNullOrWhiteSpace(NewParty.Name) || !Enum.IsDefined(typeof(enPartyTypeDTO.enPartyType), NewParty.PartyType))
            {
                return BadRequest("Invalid Party data.");
            }

            FindPartyResponseDTO Response = await _PartyServices.AddPartyAsync(NewParty);

            return Ok(Response);

        }



        [HttpPut()]
        [ProducesResponseType(typeof(FindPartyResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FindPartyResponseDTO>> UpdatePartyAsync([FromBody] UpdatePartyRequestDTO PartyDTO)
        {
            if (PartyDTO.PartyID <= 0)
            {
                return BadRequest($"Not accepted ID {PartyDTO.PartyID}");
            }

            FindPartyResponseDTO Response = await _PartyServices.UpdatePartyAsync(PartyDTO);

            return Ok(Response);

        }




        [HttpGet("{ID:int}")]

        [ProducesResponseType(typeof(FindPartyResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FindPartyResponseDTO>> FindPartyByID([FromRoute(Name = "ID")] int PartyID)
        {

            if (PartyID < 0)
            {
                return BadRequest($"Not accepted ID {PartyID}");
            }

            FindPartyResponseDTO Response = await _PartyServices.FindPartyByIDAsync(PartyID);

            if (Response is null)
            {
                return NotFound($"Party with ID {PartyID} not found.");
            }

            return Ok(Response);

        }



        [HttpGet("{Name}")]

        [ProducesResponseType(typeof(FindPartyResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<FindPartyResponseDTO>>> FindPartyByNameAsync([FromRoute(Name = "Name")] string PartyName)
        {

            if (PartyName is null || string.IsNullOrWhiteSpace(PartyName))
            {
                return BadRequest($"Not accepted Name {PartyName}");
            }

            var PartiesList = new List<FindPartyResponseDTO>();

            PartiesList = await _PartyServices.FindPartyByNameAsync(PartyName);

            if (PartiesList.Count == 0)
            {
                return NotFound($"Party with Name {PartyName} not found.");
            }

            return Ok(PartiesList);

        }



        [HttpGet]
        [ProducesResponseType(typeof(GetAllPartiesResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GetAllPartiesResponseDTO>>> GetAllPartiesAsync(int? PartyType = null)
        {

            var PartiesList = new List<GetAllPartiesResponseDTO>();

            PartiesList = await _PartyServices.GetAllPartiesAsync(PartyType);

            if (PartiesList.Count == 0)
            {
                return NotFound($"Parties not found.");
            }

            return Ok(PartiesList);

        }


        [HttpDelete()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePartyAsync(int PartyID)
        {
            if (PartyID < 1)
            {
                return BadRequest($"Not accepted ID {PartyID}");
            }

            bool IsDeleted = await _PartyServices.DeletePartyAsync(PartyID);
            if (!IsDeleted)
            {
                return NotFound($"Party with ID {PartyID} not found!");
            }

            return Ok($"Party with ID {PartyID} has been deleted.");
        }
    }
}
