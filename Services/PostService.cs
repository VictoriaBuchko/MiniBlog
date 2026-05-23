using MiniBlog.Models;
using MiniBlog.Repositories;

namespace MiniBlog.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;

        public PostService(IPostRepository postRepository)
        {
            _postRepository = postRepository;
        }

        public async Task<IEnumerable<Post>> GetAllAsync()
        {
            return await _postRepository.GetAllAsync();
        }

        public async Task<Post?> GetByIdAsync(int id)
        {
            return await _postRepository.GetByIdAsync(id);
        }

        public async Task<Post?> GetBySlugAsync(string slug)
        {
            return await _postRepository.GetBySlugAsync(slug);
        }

        public async Task<IEnumerable<Post>> GetByCategorySlugAsync(string categorySlug)
        {
            return await _postRepository.GetByCategorySlugAsync(categorySlug);
        }

        public async Task<IEnumerable<Post>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await _postRepository.GetAllAsync();

            return await _postRepository.SearchAsync(query);
        }

        public async Task<Post> CreateAsync(string title, string content, string imageUrl, List<int> categoryIds)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("заголовок поста не може бути порожнім");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("вміст поста не може бути порожнім");

            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new ArgumentException("посилання на картинку не може бути порожнім");

            var slug = GenerateSlug(title);

            var post = new Post
            {
                Title = title,
                Slug = slug,
                Content = content,
                ImageUrl = imageUrl
            };

            return await _postRepository.CreateAsync(post, categoryIds);
        }

        public async Task<Post?> UpdateAsync(int id, string title, string content, string imageUrl, List<int> categoryIds)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("заголовок поста не може бути порожнім");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("вміст поста не може бути порожнім");

            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new ArgumentException("посилання на картинку не може бути порожнім");

            var post = await _postRepository.GetByIdAsync(id);
            if (post == null) return null;

            post.Title = title;
            post.Slug = GenerateSlug(title);
            post.Content = content;
            post.ImageUrl = imageUrl;

            return await _postRepository.UpdateAsync(post, categoryIds);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _postRepository.DeleteAsync(id);
        }

        private static string GenerateSlug(string title)
        {
            var slug = title.ToLower()
                .Replace(" ", "-")
                .Replace("'", "")
                .Replace("\"", "")
                .Replace(",", "")
                .Replace(".", "");

            //додаємо унікальність через timestamp
            return $"{slug}-{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}";
        }
    }
}
