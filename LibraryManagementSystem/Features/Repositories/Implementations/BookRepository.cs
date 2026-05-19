using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Repositories.Implementations
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(AppDbContext context) : base(context) { }

        public async Task<List<Book>> GetAllWithAuthorAsync() =>
            await _dbSet.Include(b => b.Author).ToListAsync();

        public async Task<Book?> GetByIdWithAuthorAsync(int id) =>
            await _dbSet.Include(b => b.Author)
                        .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<Book?> GetByISBNAsync(string isbn) =>
            await _dbSet.FirstOrDefaultAsync(b =>
                b.ISBN != null && b.ISBN == isbn);

        public async Task<List<Book>> SearchAsync(string keyword) =>
            await _dbSet.Include(b => b.Author)
                        .Where(b =>
                            b.Title.Contains(keyword) ||
                            (b.ISBN != null && b.ISBN.Contains(keyword)) ||
                            (b.Genre != null && b.Genre.Contains(keyword)) ||
                            b.Author.FirstName.Contains(keyword) ||
                            b.Author.LastName.Contains(keyword))
                        .ToListAsync();




    }
}
