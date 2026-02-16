using PersonalFinanceAPI.Models.Enums;

namespace PersonalFinanceAPI.DTOs.Transaction
{
    public class UpdateTransactionDto
    {
        public string? Description { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? Date { get; set; }
        public TransactionType? Type { get; set; }
        public long? CategoryId { get; set; }

        public bool HasAnyValue()
        {
            return Description != null || Amount.HasValue || Date.HasValue || Type.HasValue || CategoryId.HasValue;
        }
    }
}
