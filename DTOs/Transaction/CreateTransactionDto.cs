using PersonalFinanceAPI.Models.Enums;

namespace PersonalFinanceAPI.DTOs.Transaction
{
    public class CreateTransactionDto
    {
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public long CategoryId { get; set; }

    }
}
