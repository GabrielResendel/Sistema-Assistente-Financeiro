using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Repository.Interface
{
    public interface IRevenuesRepository
    {
        Task CreateRevenues (Revenues revenues);
        Task<List<Revenues>> GetAllRevenuesByUserId(int userId);
        Task EditRevenues (Revenues revenues);
        Task<Revenues?> GetRevenuesById(int id, int userId);
        Task DeleteRevenues (Revenues revenues);
    }
}
