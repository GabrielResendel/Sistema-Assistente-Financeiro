using FinaceAssistWeb.DTO;
using FinaceAssistWeb.Models;
using FinaceAssistWeb.Repository.Interface;
using FinaceAssistWeb.Service.Interface;

namespace FinaceAssistWeb.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public Task<List<Category>> GetByUserId(int userId)
        {
            if (userId <= 0) throw new Exception("Usuario nao encontrado");
            return _categoryRepository.GetByUserId(userId);
        }

        public Task<Category?> GetById(int id, int userId)
        {
            if (userId <= 0) throw new Exception("Usuario nao encontrado");
            return _categoryRepository.GetById(id, userId);
        }

        public async Task Create(CategoryDTO dto)
        {
           
            if (dto.UserId <= 0) throw new Exception("Usuario nao encontrado");
            if (string.IsNullOrWhiteSpace(dto.Name)) throw new Exception("Nome da categoria obrigatorio");
            if (dto.Name.Length > 60) throw new Exception("Nome da categoria muito grande");
            if (!string.IsNullOrEmpty(dto.Description) && dto.Description.Length > 200)
                throw new Exception("Descricao da categoria muito grande");
            var item = new Category
            {
                UserId = dto.UserId,
                Name = dto.Name,
                Description = dto.Description
            };
            await _categoryRepository.Create(item);
        }

        public async Task Update(CategoryDTO dto, int userId, int id)
        {
            var category = await _categoryRepository.GetById(id, userId);
            if (userId <= 0) throw new Exception("Usuario nao encontrado");
            if (category == null) throw new Exception("Categoria invalida");


            category.Name = dto.Name;
            category.Description = dto.Description;

            await _categoryRepository.Update(category);
        }

        public async Task Delete(int id, int userId)
        {
            if (userId <= 0) throw new Exception("Usuario nao encontrado");

            var exist = await _categoryRepository.GetById(id, userId);
            if (exist == null) throw new Exception("Categoria nao encontrada");

            await _categoryRepository.Delete(exist);
        }
    }
}

