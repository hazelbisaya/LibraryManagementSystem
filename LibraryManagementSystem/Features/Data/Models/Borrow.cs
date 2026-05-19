using LibraryManagementSystem.Features.Data.Enums;

namespace LibraryManagementSystem.Features.Data.Models
{
    public class Borrow
    {
        public int Id { get; set; }

        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

        public DateTime DueDate { get; set; }

        public BorrowStatus Status { get; set; } = BorrowStatus.Active;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Keys
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        // Navigation
        public Return? Return { get; set; }

    }
}
