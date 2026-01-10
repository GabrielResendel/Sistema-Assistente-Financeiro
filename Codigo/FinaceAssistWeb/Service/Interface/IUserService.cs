using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Service.Interface
{
    public interface IUserService
    {
        Task CreateUser(UserDTO dto);
        Task<User> GetById(int userid);
    }
}
