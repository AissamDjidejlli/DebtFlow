using DeptFlow.BL.Interfaces.Repositories;
using DeptFlow.BL.Interfaces.Services;
using DeptFlow.DTOs.Parties.Requests;
using DeptFlow.DTOs.Parties.Responses;

namespace DeptFlow.BL
{

    public class PartyServices : IPartyServices
    {
        private readonly IPartyRepository _PartyRepository;

        public PartyServices(IPartyRepository PartyRepository)
        {
            _PartyRepository = PartyRepository;
        }

        public Task<FindPartyResponseDTO> AddPartyAsync(AddPartyRequestDTO NewParty)
        {
            ArgumentNullException.ThrowIfNull(NewParty);

            return _PartyRepository.AddPartyAsync(NewParty);
        }

        public Task<FindPartyResponseDTO> FindPartyByIDAsync(int PartyID)
        {
            if (PartyID <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(PartyID), "PartyID must be greater than zero.");

            return _PartyRepository.FindPartyByIDAsync(PartyID);
        }

        public Task<List<FindPartyResponseDTO>> FindPartyByNameAsync(string PartyName)
        {
            if (string.IsNullOrWhiteSpace(PartyName))
                throw new ArgumentException(
                    "PartyName cannot be empty.", nameof(PartyName));

            return _PartyRepository.FindPartyByNameAsync(PartyName);
        }

        public Task<FindPartyResponseDTO> UpdatePartyAsync(UpdatePartyRequestDTO PartyDTO)
        {
            ArgumentNullException.ThrowIfNull(PartyDTO);

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(PartyDTO.PartyID);

            return _PartyRepository.UpdatePartyAsync(PartyDTO);
        }

        public Task<List<GetAllPartiesResponseDTO>> GetAllPartiesAsync(int? PartyType = null)
        {
            return _PartyRepository.GetAllPartiesAsync(PartyType);
        }

        public async Task<bool> DeletePartyAsync(int PartyID)
        {

            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(PartyID);

            bool IsDeleted = await _PartyRepository.DeletePartyAsync(PartyID);

            if (!IsDeleted)
                throw new InvalidOperationException(
                    $"Failed to delete party with ID {PartyID}.");

            return IsDeleted;
        }
    }
}
