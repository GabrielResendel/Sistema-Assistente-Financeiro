using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using FinaceAssistWeb.Service.Interface;

namespace FinaceAssistWeb.Service
{
    public class ExpensesService : IExpensesService
    {
        private readonly IExpensesRepository _expensesRepository;
        public ExpensesService(IExpensesRepository expensesRepository)
        {
            _expensesRepository = expensesRepository;
        }

        public async Task CreateExpenses(ExpensesDTO dto)
        {
            if (dto.UserId <= 0) throw new Exception("Usuario nao encontrado");
            if (dto.CategoryId <= 0) throw new Exception("Categoria invalida");
            if (dto.Value <= 0) throw new Exception("O valor deve ser maior que zero");
            if (string.IsNullOrEmpty(dto.TypeExit) || dto.TypeExit.Length > 20) throw new Exception("Tipo de saída invalida");
            if (dto.Date > DateTime.Now) throw new Exception("Data invalida");
            if (string.IsNullOrEmpty(dto.Description) || dto.Description.Length > 100) throw new Exception("Descricao invalida ou maior que 100 caracteres");

            var iten = new Expenses
            {
                UserId = dto.UserId,
                CategoryId = dto.CategoryId,
                Value = dto.Value,
                TypeExit = dto.TypeExit,
                Date = dto.Date,
                Description = dto.Description
            };
            await _expensesRepository.CreateExpenses(iten);
        }

        public async Task DeleteExpenses(int userId, int expenseId)
        {
            var exist = await _expensesRepository.GetById(expenseId, userId);
            if (exist == null) throw new Exception("Despesa nao encontrada");

            await _expensesRepository.DeleteExpenses(exist);
        }

        public async Task<Expenses?> GetById(int id, int userId)
        {
            var exist = await _expensesRepository.GetById(id, userId);
            if (exist == null)
            {
                throw new Exception("Despesa nao encontrada");
            }
            return exist;
        }

        public async Task<List<Expenses>> GetByUserID(int Userid)
        {
            if (Userid == null|| Userid <= 0) throw new Exception("Usuario nao encontrado");
            var exist = await _expensesRepository.GetByUserID(Userid);
            return exist;
        }

        public async Task UpdateExpenses(ExpensesDTO dto, int Id, int UserId)
        {
            var expense = await _expensesRepository.GetById(Id, UserId);
            if (expense == null)
            {
                throw new Exception("Despesa nao encontrada");
            }
            expense.CategoryId = dto.CategoryId;
            expense.Value = dto.Value;
            expense.TypeExit = dto.TypeExit;
            expense.Date = dto.Date;
            expense.Description = dto.Description;
            await _expensesRepository.UpdateExpenses(expense);
        }
    }
}