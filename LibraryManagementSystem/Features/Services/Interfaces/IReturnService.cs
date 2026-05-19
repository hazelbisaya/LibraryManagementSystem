using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Services.Interfaces
{
    public interface IReturnService
    {
        Task<List<Return>> GetAllWithDetailsAsync();
        Task<Return?> GetByBorrowIdAsync(int borrowId);
        Task ProcessReturnAsync(int borrowId, string? condition, string? remarks, decimal lateFee);
        Task DeleteAsync(int id);

    }
}
