using System.ComponentModel.DataAnnotations;

namespace DeptFlow.DTOs.Debts.Requests;

public record CreateNewDebtRequestDTO(

    [Range(1, int.MaxValue,
        ErrorMessage = "CreditorID must be greater than 0.")]
    int CreditorID,

    [Range(1, int.MaxValue,
        ErrorMessage = "DebtorID must be greater than 0.")]
    int DebtorID,

    [Range(typeof(decimal), "0.0001", "79228162514264337593543950335",
        ErrorMessage = "TotalAmount must be greater than 0.")]
    decimal TotalAmount,

    [StringLength(1000, MinimumLength = 10,
        ErrorMessage = "Note must be between 10 and 1000 characters.")]
    string? Note,

    DateOnly? DueDate,

    [Range(1, int.MaxValue,
        ErrorMessage = "CurrencyID must be greater than 0.")]
    int CurrencyID
);
