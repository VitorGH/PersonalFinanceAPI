using PersonalFinanceAPI.Models;

namespace PersonalFinanceAPI.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllByUserIdAsync(long userId);
        Task<Category?> GetByIdAsync(long id, long userId);
        Task<Category> CreateAsync(Category category);
        Task<Category> UpdateAsync(Category category);
        Task DeleteAsync(Category category);
        Task<bool> HasTransactionsAsync(long categoryId);
    }
}
