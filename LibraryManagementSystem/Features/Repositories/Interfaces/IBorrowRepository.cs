using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Repositories.Interfaces
{
    public interface IBorrowRepository : IGenericRepository<Borrow>
    {
        Task<List<Borrow>> GetAllWithDetailsAsync();
        Task<Borrow?> GetByIdWithDetailsAsync(int id);
        Task<List<Borrow>> GetByUserIdAsync(int userId);
        Task<List<Borrow>> GetActiveByUserAsync(int userId);
        Task<bool> HasActiveBorrowAsync(int userId, int bookId);

    }
}
