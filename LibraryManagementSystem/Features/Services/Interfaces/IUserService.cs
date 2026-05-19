using LibraryManagementSystem.Features.Data.Models;

namespace LibraryManagementSystem.Features.Services.Interfaces
{
    public interface IUserService
    {
        Task RegisterAsync(User user);
        Task<User?> LoginAsync(string username, string password);
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(int id);


    }
}
