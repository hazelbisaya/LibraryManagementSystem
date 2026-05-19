using LibraryManagementSystem.Features.Data;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Repositories.Implementations
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(AppDbContext context) : base(context) { }

        public async Task<Author?> GetByNameAsync(string firstName, string lastName) =>
            await _dbSet.FirstOrDefaultAsync(a =>
                a.FirstName.ToLower() == firstName.ToLower() &&
                a.LastName.ToLower() == lastName.ToLower());
    }
}
