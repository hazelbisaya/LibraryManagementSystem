using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Repositories.Interfaces
{
    public interface IAuthorRepository : IGenericRepository<Author>
    {
        Task<Author?> GetByNameAsync(string firstName, string lastName);
    }
}
