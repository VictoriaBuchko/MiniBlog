using MiniBlog.Models;
using MiniBlog.Repositories;

namespace MiniBlog.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _categoryRepository.GetAllAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _categoryRepository.GetByIdAsync(id);
        }

        public async Task<Category?> GetBySlugAsync(string slug)
        {
            return await _categoryRepository.GetBySlugAsync(slug);
        }

        public async Task<Category> CreateAsync(string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("назва категорії не може бути порожньою");

            var slug = GenerateSlug(name);

            var category = new Category
            {
                Name = name,
                Slug = slug,
                Description = description
            };

            return await _categoryRepository.CreateAsync(category);
        }

        public async Task<Category?> UpdateAsync(int id, string name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("назва категорії не може бути порожньою");

            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return null;

            category.Name = name;
            category.Slug = GenerateSlug(name);
            category.Description = description;

            return await _categoryRepository.UpdateAsync(category);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _categoryRepository.DeleteAsync(id);
        }

        private static string GenerateSlug(string name)
        {
            return name.ToLower()
                .Replace(" ", "-")
                .Replace("'", "")
                .Replace("\"", "")
                .Replace(",", "")
                .Replace(".", "");
        }
    }
}
