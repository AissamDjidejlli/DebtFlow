namespace DeptFlow.DTOs.Debts.Responses;

public record CreateNewDebtResponseDTO(
    int DebtID,
    string Creditor,
    string Debtor,
    decimal TotalAmount,
    DateTime CreatedAt,
    DateOnly? DueDate,
    string? Note,
    string DebtStatus,
    string CreatedByUser,
    string CurrencyCode

);
