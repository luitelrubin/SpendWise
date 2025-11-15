using SpendWise.Models;

namespace SpendWise.Data.Services
{
    public interface IExpensesService
    {
        Task<IEnumerable<Expense>> GetAllAsync(string userId);
        Task<Expense?> GetExpenseAsync(int id, string userId);
        Task AddAsync(Expense expense);

        Task UpdateAsync(Expense expense, string userId);

        Task DeleteAsync(int id, string userId);

        IQueryable GetChartData(string userId);
    }
}
