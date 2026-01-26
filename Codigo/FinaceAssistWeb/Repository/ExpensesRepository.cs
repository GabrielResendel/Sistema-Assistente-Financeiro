using FinaceAssistWeb.Data;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinaceAssistWeb.Repository
{
    public class ExpensesRepository : IExpensesRepository
    {
        private readonly ContextDb _context;
        public ExpensesRepository(ContextDb context)
        {
            _context = context;
        }
        public async Task<List<Expenses>> GetByUserID(int Userid)
        {
            return await _context.Expense
                .Where(e => e.UserId == Userid)
                .Include(r => r.Category)
                .OrderByDescending(e => e.Date)
                .ToListAsync();
        }

        public async Task<Expenses?> GetById(int id, int userId)
        {
            return await _context.Expense
                .FirstOrDefaultAsync(e => e.Id == id && e.UserId == userId);
        }

        public async Task CreateExpenses(Expenses expense)
        {
           await _context.Expense.AddAsync(expense);
           await  _context.SaveChangesAsync();
        }

        public async Task UpdateExpenses(Expenses expense)
        {
           _context.Expense.Update(expense);
              await _context.SaveChangesAsync();
        }

        public async Task DeleteExpenses(Expenses expenses)
        {
            _context.Expense.Remove(expenses);
            await _context.SaveChangesAsync();
        }
       
        
    }
}
