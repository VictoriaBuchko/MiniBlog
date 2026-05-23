using Microsoft.EntityFrameworkCore;
using MiniBlog.Data;
using MiniBlog.Models;

namespace MiniBlog.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _context;

        public PostRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Post>> GetAllAsync()
        {
            return await _context.Posts
                .Include(p => p.PostCategories)
                    .ThenInclude(pc => pc.Category)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Post?> GetByIdAsync(int id)
        {
            return await _context.Posts
                .Include(p => p.PostCategories)
                    .ThenInclude(pc => pc.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Post?> GetBySlugAsync(string slug)
        {
            return await _context.Posts
                .Include(p => p.PostCategories)
                    .ThenInclude(pc => pc.Category)
                .FirstOrDefaultAsync(p => p.Slug == slug);
        }

        public async Task<IEnumerable<Post>> GetByCategorySlugAsync(string categorySlug)
        {
            return await _context.Posts
                .Include(p => p.PostCategories)
                    .ThenInclude(pc => pc.Category)
                .Where(p => p.PostCategories
                    .Any(pc => pc.Category.Slug == categorySlug))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> SearchAsync(string query)
        {
            return await _context.Posts
                .Include(p => p.PostCategories)
                    .ThenInclude(pc => pc.Category)
                .Where(p => p.Title.ToLower().Contains(query.ToLower()) ||
                            p.Content.ToLower().Contains(query.ToLower()))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Post> CreateAsync(Post post, List<int> categoryIds)
        {
            post.CreatedAt = DateTime.UtcNow;
            post.UpdatedAt = DateTime.UtcNow;

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            foreach (var categoryId in categoryIds)
            {
                _context.PostCategories.Add(new PostCategory
                {
                    PostId = post.Id,
                    CategoryId = categoryId
                });
            }

            await _context.SaveChangesAsync();
            return post;
        }

        public async Task<Post> UpdateAsync(Post post, List<int> categoryIds)
        {
            post.UpdatedAt = DateTime.UtcNow;

            //видаляємо старі категорії
            var oldCategories = _context.PostCategories
                .Where(pc => pc.PostId == post.Id);
            _context.PostCategories.RemoveRange(oldCategories);

            //додаємо нові категорії
            foreach (var categoryId in categoryIds)
            {
                _context.PostCategories.Add(new PostCategory
                {
                    PostId = post.Id,
                    CategoryId = categoryId
                });
            }

            _context.Entry(post).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return false;

            _context.Posts.Remove(post);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Posts.AnyAsync(p => p.Id == id);
        }
    }
}
