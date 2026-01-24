using FinaceAssistWeb.Data;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinaceAssistWeb.Repository
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ContextDb _context;
        public CategoryRepository(ContextDb context)
        {
            _context = context;
        }

        public async Task<List<Category>> GetByUserId(int userId)
        {
            return await _context.Categories
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetById(int id, int userId)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);
        }

        public async Task Create(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}

