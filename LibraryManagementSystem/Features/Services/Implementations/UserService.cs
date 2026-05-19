using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using LibraryManagementSystem.Features.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo) => _repo = repo;

        public async Task RegisterAsync(User user)
        {
            var existing = await _repo.GetByUsernameAsync(user.Username);
            if (existing != null)
                throw new Exception("An account with this email already exists.");

            user.Password = Hash(user.Password);
            user.CreatedAt = DateTime.UtcNow;
            await _repo.AddAsync(user);
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            var user = await _repo.GetByUsernameAsync(username);
            if (user is null) return null;
            return user.Password == Hash(password) ? user : null;
        }

        public Task<List<User>> GetAllUsersAsync() => _repo.GetAllAsync();
        public Task<User?> GetUserByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task UpdateUserAsync(User user) => _repo.UpdateAsync(user);
        public Task DeleteUserAsync(int id) => _repo.DeleteAsync(id);

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(
                sha.ComputeHash(Encoding.UTF8.GetBytes(input)));


        }
    }
}
