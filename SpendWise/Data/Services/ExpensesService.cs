using SpendWise.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

namespace SpendWise.Data.Services;

public class ExpensesService : IExpensesService
{
    private readonly SpendWiseDbContext _context;
    public ExpensesService(SpendWiseDbContext context)
    {
        _context = context;
    }
    public async Task AddAsync(Expense expense)
    {
        _context.Add(expense);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Expense>> GetAllAsync(string userId)
    {
        var expenses = await _context.Expenses.Where(e => e.UserId == userId).ToListAsync();
        return expenses;
    }
    public async Task<Expense?> GetExpenseAsync(int id, string userId)
    {
        // var expense = await _context.Expenses.FindAsync(id);
        var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        return expense;
    }
    public async Task DeleteAsync(int id, string userId)
    {
        // var expense = await _context.Expenses.FindAsync(id);
        var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
        }
    }

    public async Task UpdateAsync(Expense expense, string userId)
    {
        // var curExpense = await _context.Expenses.FindAsync(expense.Id);
        var curExpense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == expense.Id && e.UserId == userId);
        if (curExpense == null) return;

        curExpense.Description = expense.Description;
        curExpense.Amount = expense.Amount;
        curExpense.Category = expense.Category;
        curExpense.Date = expense.Date;

        await _context.SaveChangesAsync();
    }

    public IQueryable GetChartData(string userId)
    {
        var data = _context.Expenses
            .Where(e => e.UserId == userId)
            .GroupBy(e => e.Category)
            .Select(g => new
            {
                Category = g.Key,
                Total = g.Sum(e => e.Amount)
            });
        return data;
    }

}