using MiniBlog.Models;

namespace MiniBlog.Services
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllAsync();
        Task<Post?> GetByIdAsync(int id);
        Task<Post?> GetBySlugAsync(string slug);
        Task<IEnumerable<Post>> GetByCategorySlugAsync(string categorySlug);
        Task<IEnumerable<Post>> SearchAsync(string query);
        Task<Post> CreateAsync(string title, string content, string imageUrl, List<int> categoryIds);
        Task<Post?> UpdateAsync(int id, string title, string content, string imageUrl, List<int> categoryIds);
        Task<bool> DeleteAsync(int id);
    }
}
