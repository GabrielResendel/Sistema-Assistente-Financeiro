using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Repository.Interface
{
    public interface IExpensesRepository
    {
        Task<List<Expenses>> GetByUserID(int Userid);
        Task<Expenses?> GetById(int id, int userId);
        Task CreateExpenses(Expenses expense);
        Task UpdateExpenses(Expenses expense);
        Task DeleteExpenses(Expenses expenses);
    }
}
