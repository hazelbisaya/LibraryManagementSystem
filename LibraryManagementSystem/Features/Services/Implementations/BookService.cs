using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using LibraryManagementSystem.Features.Services.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class BookService : IBookService
    {

        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo) => _repo = repo;

        public Task<List<Book>> GetAllAsync() => _repo.GetAllAsync();
        public Task<List<Book>> GetAllWithAuthorAsync() => _repo.GetAllWithAuthorAsync();
        public Task<Book?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task<Book?> GetByIdWithAuthorAsync(int id) => _repo.GetByIdWithAuthorAsync(id);
        public Task<List<Book>> SearchAsync(string kw) => _repo.SearchAsync(kw);
        public Task UpdateAsync(Book book) => _repo.UpdateAsync(book);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

        public async Task AddAsync(Book book)
        {
            if (!string.IsNullOrEmpty(book.ISBN))
            {
                var existing = await _repo.GetByISBNAsync(book.ISBN);
                if (existing != null)
                    throw new Exception($"A book with ISBN '{book.ISBN}' already exists.");
            }
            book.AvailableCopies = book.TotalCopies;
            book.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(book);

        }
    }
}
