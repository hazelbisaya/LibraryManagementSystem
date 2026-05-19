using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Repositories.Interfaces
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<List<Book>> GetAllWithAuthorAsync();
        Task<Book?> GetByIdWithAuthorAsync(int id);
        Task<Book?> GetByISBNAsync(string isbn);
        Task<List<Book>> SearchAsync(string keyword);

    }
}
