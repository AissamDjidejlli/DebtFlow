using DeptFlow.DTOs.Parties.Requests;
using DeptFlow.DTOs.Parties.Responses;
namespace DeptFlow.BL.Interfaces.Repositories;


public interface IPartyRepository
{
    Task<FindPartyResponseDTO> AddPartyAsync(AddPartyRequestDTO NewParty);

    Task<FindPartyResponseDTO> FindPartyByIDAsync([property: Range(1, int.MaxValue, ErrorMessage = "Invalid Party ID.")] int PartyID);

    Task<List<FindPartyResponseDTO>> FindPartyByNameAsync(string? PartyName);

    Task<FindPartyResponseDTO> UpdatePartyAsync(UpdatePartyRequestDTO PartyDTO);

    Task<List<GetAllPartiesResponseDTO>> GetAllPartiesAsync(int? PartyType = null);

    Task<bool> DeletePartyAsync(int PartyID);
}
