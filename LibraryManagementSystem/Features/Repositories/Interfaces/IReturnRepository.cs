using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Repositories.Interfaces
{
    public interface IReturnRepository : IGenericRepository<Return>
    {
        Task<List<Return>> GetAllWithDetailsAsync();
        Task<Return?> GetByBorrowIdAsync(int borrowId);

    }
}
