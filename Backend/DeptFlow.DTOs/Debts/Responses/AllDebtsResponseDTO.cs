namespace DeptFlow.DTOs.Debts.Requests;

public record AllDebtsResponseDTO(
   int DebtID,
   string CreditorName,
   string DebtorName,
   decimal TotalAmount,
   DateTime CreatedAt,
   DateOnly? DueDate,
   string? Notes,
   string DebtsStatus,
   string CreatedByUser,
   string CurrencyCode
);
