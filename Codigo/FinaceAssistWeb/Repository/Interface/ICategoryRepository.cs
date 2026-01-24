using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Repository.Interface
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetByUserId(int userId);
        Task<Category?> GetById(int id, int userId);
        Task Create(Category category);
        Task Update(Category category);
        Task Delete(Category category);
    }
}
