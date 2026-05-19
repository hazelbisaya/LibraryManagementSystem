using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Repositories.Implementations
{
    public class ReturnRepository : GenericRepository<Return>, IReturnRepository
    {

        public ReturnRepository(AppDbContext context) : base(context) { }

        public async Task<List<Return>> GetAllWithDetailsAsync() =>
            await _dbSet
                .Include(r => r.Borrow).ThenInclude(b => b.User)
                .Include(r => r.Borrow).ThenInclude(b => b.Book)
                .OrderByDescending(r => r.ReturnDate)
                .ToListAsync();

        public async Task<Return?> GetByBorrowIdAsync(int borrowId) =>
            await _dbSet
                .Include(r => r.Borrow).ThenInclude(b => b.User)
                .Include(r => r.Borrow).ThenInclude(b => b.Book)
                .FirstOrDefaultAsync(r => r.BorrowId == borrowId);





    }
}
