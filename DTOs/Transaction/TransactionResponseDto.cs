namespace PersonalFinanceAPI.DTOs.Transaction
{
    public class TransactionResponseDto
    {
        public long Id { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public string CategoryName { get; set; }
    }
}
