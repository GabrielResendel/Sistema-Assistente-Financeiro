using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;

namespace FinaceAssistWeb.Service.Interface
{
    public interface ILoginService
    {
        public Task<User?> Login(LoginDTO dto);
    }
}
