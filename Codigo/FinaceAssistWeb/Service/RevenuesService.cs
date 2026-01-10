using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;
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
            if (dto.UserId <= 0)
            {
                throw new Exception("Usuario nao encontrado");
            }
            else if (dto.CategoryId <= 0)
            {
                throw new Exception("Categoria invalida");
            }
            else if (dto.Value <= 0)
            {
                throw new Exception("O valor deve ser maior que zero");
            }
            else if (string.IsNullOrEmpty(dto.TypeEntry) || dto.TypeEntry.Length > 20)
            {
                throw new Exception("Tipo de entrada invalida");
            }
            else if (dto.Date == null || dto.Date > DateTime.Now)
            {
                throw new Exception("Data invalida");
            }
            else if (string.IsNullOrEmpty(dto.Description) || dto.Description.Length > 100)
            {
                throw new Exception("Descricao invalida ou maior que 100 caracteres");
            }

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

        public Task DeleteRevenues(int userId, int revenuesId)
        {
            var exist = _revenuesRepository.GetRevenuesById(revenuesId, userId);
            if (exist == null)
            {
                throw new Exception("Receita nao encontrada");
            }
            else
            {
                return _revenuesRepository.DeleteRevenues(exist.Result);
            }
        }

        public Task EditRevenues(RevenuesDTO dto)
        {
            throw new NotImplementedException();
        }

        public Task<List<Revenues>> GetAllRevenuesByUserId(int userId)
        {
            var exist = userId;
            if (exist == null || exist < 0)
            {
                throw new Exception("Usuario nao encontrado");
            }
            else
            {
                return _revenuesRepository.GetAllRevenuesByUserId(userId);
            }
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
