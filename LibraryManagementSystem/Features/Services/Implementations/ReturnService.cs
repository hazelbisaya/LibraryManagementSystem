using LibraryManagementSystem.Features.Data.Enums;
using LibraryManagementSystem.Features.Data.Models;
using LibraryManagementSystem.Features.Repositories.Interfaces;
using LibraryManagementSystem.Features.Services.Interfaces;

namespace LibraryManagementSystem.Features.Services.Implementations
{
    public class ReturnService : IReturnService
    {
        private readonly IReturnRepository _repo;
        private readonly IBorrowRepository _borrowRepo;
        private readonly IBookRepository _bookRepo;

        public ReturnService(
            IReturnRepository repo,
            IBorrowRepository borrowRepo,
            IBookRepository bookRepo)
        {
            _repo = repo;
            _borrowRepo = borrowRepo;
            _bookRepo = bookRepo;
        }

        public Task<List<Return>> GetAllWithDetailsAsync() => _repo.GetAllWithDetailsAsync();
        public Task<Return?> GetByBorrowIdAsync(int borrowId) => _repo.GetByBorrowIdAsync(borrowId);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);

        public async Task ProcessReturnAsync(
            int borrowId,
            string? condition,
            string? remarks,
            decimal lateFee)
        {
            var borrow = await _borrowRepo.GetByIdWithDetailsAsync(borrowId)
                ?? throw new Exception("Borrow record not found.");

            if (borrow.Return != null)
                throw new Exception("This borrow has already been returned.");

            // Create return record
            var ret = new Return
            {
                BorrowId = borrowId,
                ReturnDate = DateTime.UtcNow,
                Condition = condition ?? "Good",
                Remarks = remarks,
                LateFee = lateFee,
                CreatedAt = DateTime.UtcNow
            };
            await _repo.AddAsync(ret);

            // Update borrow status
            borrow.Status = BorrowStatus.Returned;
            await _borrowRepo.UpdateAsync(borrow);

            // Restore available copies
            var book = await _bookRepo.GetByIdAsync(borrow.BookId);
            if (book != null)
            {
                book.AvailableCopies++;
                await _bookRepo.UpdateAsync(book);
            }
        }



    }
}
