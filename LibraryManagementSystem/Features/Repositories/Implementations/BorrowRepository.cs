using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Enums;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Repositories.Implementations
{
    public class BorrowRepository : GenericRepository<Borrow>, IBorrowRepository
    {

        public BorrowRepository(AppDbContext context) : base(context) { }

        public async Task<List<Borrow>> GetAllWithDetailsAsync() =>
            await _dbSet
                .Include(b => b.User)
                .Include(b => b.Book).ThenInclude(bk => bk.Author)
                .Include(b => b.Return)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

        public async Task<Borrow?> GetByIdWithDetailsAsync(int id) =>
            await _dbSet
                .Include(b => b.User)
                .Include(b => b.Book).ThenInclude(bk => bk.Author)
                .Include(b => b.Return)
                .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<List<Borrow>> GetByUserIdAsync(int userId) =>
            await _dbSet
                .Include(b => b.Book).ThenInclude(bk => bk.Author)
                .Include(b => b.Return)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

        public async Task<List<Borrow>> GetActiveByUserAsync(int userId) =>
            await _dbSet
                .Include(b => b.Book)
                .Where(b => b.UserId == userId && b.Status == BorrowStatus.Active)
                .ToListAsync();

        public async Task<bool> HasActiveBorrowAsync(int userId, int bookId) =>
            await _dbSet.AnyAsync(b =>
                b.UserId == userId &&
                b.BookId == bookId &&
                b.Status == BorrowStatus.Active);




    }
}
