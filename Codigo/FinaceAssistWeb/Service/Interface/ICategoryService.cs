using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Service.Interface
{
    public interface ICategoryService
    {
        Task<List<Category>> GetByUserId(int userId);
        Task<Category?> GetById(int id, int userId);
        Task Create(CategoryDTO dto);
        Task Update(CategoryDTO dto, int userId, int id);
        Task Delete(int id, int userId);
    }
}

