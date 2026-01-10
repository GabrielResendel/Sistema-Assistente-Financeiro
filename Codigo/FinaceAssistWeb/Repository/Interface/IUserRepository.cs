using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Repository.Interface
{
    public interface IUserRepository
    {
        Task CreateUser(User user);
        Task<User?> GetEmail(string email);
        Task<User?> GetById(int id);
    }
}
