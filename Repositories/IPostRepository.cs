using MiniBlog.Models;

namespace MiniBlog.Repositories
{
    public interface IPostRepository
    {
        Task<IEnumerable<Post>> GetAllAsync();
        Task<Post?> GetByIdAsync(int id);
        Task<Post?> GetBySlugAsync(string slug);
        Task<IEnumerable<Post>> GetByCategorySlugAsync(string categorySlug);
        Task<IEnumerable<Post>> SearchAsync(string query);
        Task<Post> CreateAsync(Post post, List<int> categoryIds);
        Task<Post> UpdateAsync(Post post, List<int> categoryIds);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
