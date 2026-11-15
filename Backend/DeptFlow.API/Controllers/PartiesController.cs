using DeptFlow.BL;
using DeptFlow.DTOs.Common;
using DeptFlow.DTOs.Parties.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace DeptFlow.API.Controllers
{

    [Route("api/Parties")]
    [ApiController]
    public class PartiesController : ControllerBase
    {



        [HttpPost()]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<FindPartyByIDResponseDTO>> AddParty(AddPartyDTO NewParty)
        {
            if ( NewParty is null || string.IsNullOrWhiteSpace(NewParty.Name) || !Enum.IsDefined(typeof(enPartyTypeDTO.enPartyType), NewParty.PartyType))
            {
                return BadRequest("Invalid Party data.");
            }

            int PartyID = await Parties.AddParty(NewParty);

            return CreatedAtRoute("FindPartyByID", new { PartyID = NewParty.PartyID }, NewParty);

        }



        [HttpPut()]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<UpdatePartyDTOResponse>> UpdateParty(UpdatePartyDTOResponse PartyDTO)
        {
            if (PartyDTO.PartyID is null)
            {
                return BadRequest($"Not accepted ID {PartyDTO.PartyID}");
            }

            bool IsUpdated = await Parties.UpdateParty(PartyDTO);

            if(!IsUpdated)
            {
                return NotFound($"Party with ID {PartyDTO.PartyID} not found!");
            }


            return Ok(PartyDTO);

        }




        [HttpGet("{ID}", Name = "FindPartyByID")]

        [ProducesResponseType(typeof(FindPartyByIDResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<FindPartyByIDResponseDTO>> FindPartyByID(int? PartyID)
        {

            if (PartyID is null || PartyID < 1)
            {
                return BadRequest($"Not accepted ID {PartyID}");
            }

            FindPartyByIDResponseDTO? Party = await Parties.FindPartyByID(PartyID);

            if (Party is null)
            {
                return NotFound($"Party with ID {PartyID} not found.");
            }

            return Ok(Party);

        }



        [HttpGet("{Name}")]

        [ProducesResponseType(typeof(FindPartyByNameResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<FindPartyByNameResponseDTO>>> FindPartyByName (string? PartyName)
        {

            if (PartyName is null || string.IsNullOrWhiteSpace(PartyName))
            {
                return BadRequest($"Not accepted Name {PartyName}");
            }
            
            var PartiesList = new List<FindPartyByNameResponseDTO>();

            PartiesList = await Parties.FindPartyByName(PartyName);

            if (PartiesList.Count == 0)
            {
                return NotFound($"Party with Name {PartyName} not found.");
            }

            return Ok(PartiesList);

        }



        [HttpGet("")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<GetAllPartiesDTO>>> GetAllParties(int? PartyType = null)
        {

            var PartiesList = new List<GetAllPartiesDTO>();

            PartiesList = await Parties.GetAllParties(PartyType);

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
        public async Task<ActionResult> DeleteParty(int PartyID)
        {
            if (PartyID < 1)
            {
                return BadRequest($"Not accepted ID {PartyID}");
            }

            bool IsDeleted = await Parties.DeleteParty(PartyID);
            if (!IsDeleted)
            {
                return NotFound($"Party with ID {PartyID} not found!");
            }

             return Ok($"Party with ID {PartyID} has been deleted.");             
        }
    }
}
