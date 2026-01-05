using FinaceAssistWeb.DTO;

namespace FinaceAssistWeb.Service.Interface
{
    public interface IUserService
    {
        Task CreateUser(UserDTO dto);
    }
}
