using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Service.Interface
{
    public interface IExpensesService
    {
        Task<List<Expenses>> GetByUserID(int Userid);
        Task<Expenses?> GetById(int id, int userId);
        Task CreateExpenses(ExpensesDTO dto);
        Task UpdateExpenses(ExpensesDTO dto, int UserId, int Id);
        Task DeleteExpenses(int userID, int expenseId);
    }
}
