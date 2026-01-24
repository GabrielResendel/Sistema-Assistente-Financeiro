using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Service.Interface
{
    public interface IRevenuesService
    {
        Task CreateRevenues (RevenuesDTO dto);
        Task<List<Revenues>> GetAllRevenuesByUserId(int userId);
        Task EditRevenues (RevenuesDTO dto, int Id, int UserId);
        Task<Revenues?> GetRevenuesById(int id, int userId);
        Task DeleteRevenues (int userId, int revenuesId);
    }
}
