using System.ComponentModel.DataAnnotations;

namespace DeptFlow.DTOs.Debts.Requests;


public record UpdateDebtRequestDTO
(
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "DebtID must be greater than 0.")]
    int DebtID,

    [DataType(DataType.Date)]
    DateOnly? DueDate,

    [StringLength(1000, ErrorMessage = "Notes cannot exceed 1000 characters.")]
    string? Notes
);
