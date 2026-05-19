using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using LibraryManagementSystem.Features.Services.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;

        public AuthorService(IAuthorRepository repo) => _repo = repo;

        public Task<List<Author>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Author?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task UpdateAsync(Author author) => _repo.UpdateAsync(author);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

        public async Task AddAsync(Author author)
        {
            var existing = await _repo.GetByNameAsync(author.FirstName, author.LastName);
            if (existing != null)
                throw new Exception($"Author '{author.FirstName} {author.LastName}' already exists.");
            author.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(author);


        }


    }
}
