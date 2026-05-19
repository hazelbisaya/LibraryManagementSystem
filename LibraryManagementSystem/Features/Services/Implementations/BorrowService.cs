using LibraryManagementSystem.Features.Data.Enums;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using LibraryManagementSystem.Features.Services.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class BorrowService : IBorrowService
    {

        private readonly IBorrowRepository _repo;
        private readonly IBookRepository _bookRepo;

        public BorrowService(IBorrowRepository repo, IBookRepository bookRepo)
        {
            _repo = repo;
            _bookRepo = bookRepo;
        }

        public Task<List<Borrow>> GetAllWithDetailsAsync() => _repo.GetAllWithDetailsAsync();
        public Task<Borrow?> GetByIdWithDetailsAsync(int id) => _repo.GetByIdWithDetailsAsync(id);
        public Task<List<Borrow>> GetByUserIdAsync(int userId) => _repo.GetByUserIdAsync(userId);
        public Task UpdateAsync(Borrow borrow) => _repo.UpdateAsync(borrow);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

        public async Task BorrowBookAsync(int userId, int bookId, DateTime dueDate)
        {
            // Check book availability
            var book = await _bookRepo.GetByIdAsync(bookId)
                ?? throw new Exception("Book not found.");

            if (book.AvailableCopies <= 0)
                throw new Exception("No available copies of this book.");

            // Check if user already has active borrow for this book
            var hasActive = await _repo.HasActiveBorrowAsync(userId, bookId);
            if (hasActive)
                throw new Exception("You already have an active borrow for this book.");

            // Create borrow record
            var borrow = new Borrow
            {
                UserId = userId,
                BookId = bookId,
                BorrowDate = DateTime.UtcNow,
                DueDate = dueDate,
                Status = BorrowStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(borrow);

            // Reduce available copies
            book.AvailableCopies--;
            await _bookRepo.UpdateAsync(book);
        }

        public async Task MarkOverdueAsync()
        {
            var all = await _repo.GetAllWithDetailsAsync();
            var overdue = all.Where(b =>
                b.Status == BorrowStatus.Active &&
                b.DueDate < DateTime.UtcNow).ToList();

            foreach (var b in overdue)
            {
                b.Status = BorrowStatus.Overdue;
                await _repo.UpdateAsync(b);
            }
        }

    }
}
