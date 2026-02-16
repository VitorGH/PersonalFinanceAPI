using PersonalFinanceAPI.Models.Enums;

namespace PersonalFinanceAPI.Models
{
    public class Transaction
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }
        public long CategoryId { get; set; }
        public Category Category { get; set; }
        public long UserId { get; set; }
        public User User { get; set; }
    }
}
