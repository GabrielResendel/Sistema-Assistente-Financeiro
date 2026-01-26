using FinaceAssistWeb.Data;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace FinaceAssistWeb.Repository
{
    public class RevenuesRepository : IRevenuesRepository
    {
        private readonly ContextDb _context;
        public RevenuesRepository(ContextDb context)
        {
            _context = context;
        }

        public async Task CreateRevenues(Revenues revenues)
        {
            await _context.Revenue.AddAsync(revenues);
            await  _context.SaveChangesAsync();

        }

        public async Task DeleteRevenues(Revenues revenues)
        {
            _context.Revenue.Remove(revenues);
            await _context.SaveChangesAsync();

        }

        public Task EditRevenues(Revenues revenues)
        {
            _context.Revenue.Update(revenues);
            return _context.SaveChangesAsync();
        }

        public async Task<List<Revenues>> GetAllRevenuesByUserId(int userId)
        {
          return await _context.Revenue
                .Where(r => r.UserId == userId)
                .Include(r => r.Category)
                .OrderByDescending(r => r.Date)
                .ToListAsync();
        }

        public async Task<Revenues?> GetRevenuesById(int id, int userId)
        {
            return await _context.Revenue
                .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);
        }
    }
}
