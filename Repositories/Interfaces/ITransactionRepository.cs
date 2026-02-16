using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Repositories.Interfaces
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllByUserIdAsync(long userId);
        Task<Transaction?> GetByIdAsync(long id, long userId);
        Task<Transaction> CreateAsync(Transaction transaction);
        Task<Transaction> UpdateAsync(Transaction transaction);
        Task DeleteAsync(Transaction transaction);
    }
}
