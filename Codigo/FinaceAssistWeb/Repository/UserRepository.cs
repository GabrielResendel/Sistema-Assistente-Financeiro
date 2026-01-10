using FinaceAssistWeb.Data;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Numerics;

namespace FinaceAssistWeb.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly ContextDb _context;
        public UserRepository(ContextDb context)
        {
            _context = context;
        }

        public async Task CreateUser(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> GetEmail(string email)
        {
            return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<User?> GetById(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id);
        }

    }
}
