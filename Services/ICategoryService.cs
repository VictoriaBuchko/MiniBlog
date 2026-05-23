using MiniBlog.Models;

namespace MiniBlog.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task<Category?> GetBySlugAsync(string slug);
        Task<Category> CreateAsync(string name, string? description);
        Task<Category?> UpdateAsync(int id, string name, string? description);
        Task<bool> DeleteAsync(int id);
    }
}
