using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using FinaceAssistWeb.Service.Interface;
using Microsoft.AspNetCore.Identity;

namespace FinaceAssistWeb.Service
{
    public class LoginService : ILoginService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher;

        public LoginService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<User?> Login(LoginDTO dto)
        {
            var user = await _userRepository.GetEmail(dto.Email);
            if (user == null)
            {
                throw new Exception("Email ou senha incorretos.");
            }
            var result = _passwordHasher.VerifyHashedPassword(user, user.Password, dto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                throw new Exception("Email ou senha incorretos.");
            }
            return user;
        }
    }
}
