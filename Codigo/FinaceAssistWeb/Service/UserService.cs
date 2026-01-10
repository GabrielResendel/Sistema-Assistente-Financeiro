using FinaceAssistWeb.Data;
using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Repository;
using FinaceAssistWeb.Service.Interface;
using FinaceAssistWeb.Repository.Interface;
using FinaceAssistWeb.Models;
using Microsoft.AspNetCore.Identity;
using System.Data;
namespace FinaceAssistWeb.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
            _passwordHasher = new PasswordHasher<User>();
        }
        public async Task<User> GetById(int userid)
        {
            if(userid == null)
            {
               throw new Exception("Usuario nao encontrado");
            }
            
            return await _userRepository.GetById(userid);
        }
        public async Task CreateUser(UserDTO dto)
        {
            var exist = await _userRepository.GetEmail(dto.Email);
            if (exist!= null)
            {
                throw new Exception("Ja existe um registro com este email Tente outro!");

            }else if(!dto.Email.Contains("@"))
            {
                throw new Exception("Email invalido");
            }

            if (dto.Password.Length < 6)
            {
                throw new Exception("A senha deve conter no minimo 6 caracteres");
            }
            else if (dto.Password.Length > 20)
            {
                throw new Exception("A senha deve conter no maximo 20 caracteres");
            }

                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    CreatedAt = DateTime.Now
                
                };
                user.Password = _passwordHasher.HashPassword(user, dto.Password);

            await _userRepository.CreateUser(user);
        }
    }

    
}
