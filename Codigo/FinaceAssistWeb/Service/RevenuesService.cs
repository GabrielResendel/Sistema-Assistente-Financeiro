using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository;
using FinaceAssistWeb.Repository.Interface;
using FinaceAssistWeb.Service.Interface;

namespace FinaceAssistWeb.Service
{
    public class RevenuesService : IRevenuesService
    {
        private readonly IRevenuesRepository _revenuesRepository;
        public RevenuesService(IRevenuesRepository revenuesRepository)
        {
            _revenuesRepository = revenuesRepository;
        }

        public async Task CreateRevenues(RevenuesDTO dto)
        {
            if (dto.UserId <= 0) throw new Exception("Usuario nao encontrado");
            if (dto.CategoryId <= 0) throw new Exception("Categoria invalida");
            if (dto.Value <= 0) throw new Exception("O valor deve ser maior que zero");
            if (string.IsNullOrEmpty(dto.TypeEntry) || dto.TypeEntry.Length > 20) throw new Exception("Tipo de entrada invalida");
            if (dto.Date > DateTime.Now) throw new Exception("Data invalida");
            if (string.IsNullOrEmpty(dto.Description) || dto.Description.Length > 100) throw new Exception("Descricao invalida ou maior que 100 caracteres");

            var iten = new Revenues
            {
                UserId = dto.UserId,
                CategoryId = dto.CategoryId,
                Value = dto.Value,
                TypeEntry = dto.TypeEntry,
                Date = dto.Date,
                Description = dto.Description
            };
            await _revenuesRepository.CreateRevenues(iten);
        }

        public async Task DeleteRevenues(int userId, int revenuesId)
        {
            var exist = _revenuesRepository.GetRevenuesById(revenuesId, userId);
            if (exist == null) throw new Exception("Receita nao encontrada");

            await _revenuesRepository.DeleteRevenues(exist.Result);
        }

        public async Task EditRevenues(RevenuesDTO dto, int UserId , int id)
        {
            var revenue = await _revenuesRepository.GetRevenuesById(UserId,id);

            if (revenue == null)
                throw new Exception("Revenue não encontrada");

            
            revenue.Description = dto.Description;
            revenue.Value = dto.Value;
            revenue.Date = dto.Date;
            revenue.CategoryId = dto.CategoryId;

            await _revenuesRepository.EditRevenues(revenue);
        }

        public Task<List<Revenues>> GetAllRevenuesByUserId(int userId)
        {
            var exist = userId;
            if (exist == null || exist < 0)
            
                throw new Exception("Usuario nao encontrado");
            
                return _revenuesRepository.GetAllRevenuesByUserId(userId);
            
        }

        public Task<Revenues?> GetRevenuesById(int id, int userId)
        {
            var exist = _revenuesRepository.GetRevenuesById(id, userId);

            if (exist == null)
            {
                throw new Exception("Receita nao encontrada");
            }
            else
            {
                return _revenuesRepository.GetRevenuesById(id, userId);
            }
        }
    }
}
