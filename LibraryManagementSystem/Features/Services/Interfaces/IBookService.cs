using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Services.Interfaces
{
    public interface IBookService
    {
        Task<List<Book>> GetAllAsync();
        Task<List<Book>> GetAllWithAuthorAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book?> GetByIdWithAuthorAsync(int id);
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(int id);
        Task<List<Book>> SearchAsync(string keyword);
    }
}
