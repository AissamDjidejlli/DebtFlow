using DeptFlow.DTOs.Common;

namespace DeptFlow.DTOs.Parties.Responses;

public record FindPartyResponseDTO(
    int PartyID,
    string Name,
    enPartyTypeDTO.enPartyType PartyType,
    string? Email,
    string? Phone,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int CreatedByUserID
);
