using DeptFlow.DL;
using DeptFlow.DTOs.Parties.DTOs;
using Microsoft.Extensions.Configuration;

namespace DeptFlow.BL
{
    public class Parties
    {
        public static void Initialize(IConfiguration configuration)
        {
            PertiesData.Initialize(configuration);
        }

        public static Task<int> AddParty(AddPartyDTO NewParty)
        {
            if(NewParty is null)
                throw new ArgumentNullException(nameof(NewParty), " NewParty cannot be null.");

            
            return  PertiesData.AddPartyAsync(NewParty);
        }


        public static Task<FindPartyByIDResponseDTO?> FindPartyByID(int? PartyID)
        {
            if (PartyID is null)
                throw new ArgumentNullException(nameof(PartyID));

            if (PartyID <= 0)
                throw new ArgumentOutOfRangeException(nameof(PartyID), "PartyID must be greater than zero.");

            return PertiesData.FindPartyByID(PartyID);
        }

        public static Task<List<FindPartyByNameResponseDTO>> FindPartyByName(string? PartyName)
        {
            if (PartyName is null  || string.IsNullOrWhiteSpace(PartyName))
                throw new ArgumentNullException(nameof(PartyName));

            return PertiesData.FindPartyByName(PartyName);
        }


        public static Task<bool> UpdateParty(UpdatePartyDTOResponse PartyDTO)
        {

            if (PartyDTO.PartyID is null || PartyDTO.PartyID <= 0)
                throw new ArgumentOutOfRangeException(nameof(PartyDTO.PartyID), "Invalid ID Value.");

            return PertiesData.UpdateParty(PartyDTO);
        }




        public static Task<List<GetAllPartiesDTO>> GetAllParties(int? PartyType = null)
        {
            return PertiesData.GetAllParties(PartyType);
        }



        public static async Task<bool> DeleteParty(int PartyID)
        {

             bool IsDeleted = await PertiesData.DeletePartyAsync(PartyID);

            if(!IsDeleted)
                throw new InvalidOperationException($"Failed to delete party with ID {PartyID}.");

            return IsDeleted;
        }

    }
}
