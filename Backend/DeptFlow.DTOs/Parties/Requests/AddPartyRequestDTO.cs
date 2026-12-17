
using System.ComponentModel.DataAnnotations;
using DeptFlow.DTOs.Common;

namespace DeptFlow.DTOs.Parties.Requests;

public record AddPartyRequestDTO(

    [property: EmailAddress(ErrorMessage = "Invalid email address.")]
    string? Email,


    [property: Phone(ErrorMessage = "Invalid phone number.")]
    string? Phone,

    string? Notes,

    [property: EnumDataType(typeof(enPartyTypeDTO.enPartyType),
        ErrorMessage = "Invalid party type.")]
    enPartyTypeDTO.enPartyType PartyType,

    [Required]
    [StringLength(200, MinimumLength = 3)]
    [property: Required(ErrorMessage = "Name is required.")]
    string Name,

    [Required]
    [property: Range(1, int.MaxValue,
        ErrorMessage = "Invalid user ID.")]
    int CreatedByUserID
);
