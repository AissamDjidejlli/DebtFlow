using System.ComponentModel.DataAnnotations;

namespace DeptFlow.DTOs.Parties.Requests;

public record UpdatePartyRequestDTO(

    [property: Range(1, int.MaxValue, ErrorMessage = "Invalid Party ID.")]
    int PartyID,

    [property: StringLength(200, ErrorMessage = "Name cannot exceed 200 characters.")]
    string Name,

    [property: EmailAddress(ErrorMessage = "Invalid email address.")]
    string? Email,

    [property: Phone(ErrorMessage = "Invalid phone number.")]
    string? Phone,

    string? Notes
);
