using DeptFlow.DTOs.Parties.Enums;

namespace DeptFlow.DTOs.Parties.Responses;

public record FindPartyResponseDTO(
    int PartyID,
    string Name,
    enPartyType PartyType,
    string? Email,
    string? Phone,
    string? Notes,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int CreatedByUserID
);
