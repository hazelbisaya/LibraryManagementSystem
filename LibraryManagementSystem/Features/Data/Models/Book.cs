using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Features.Data.Models
{
    public class Book
    {

        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [MaxLength(100)]
        public string? Genre { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        public int TotalCopies { get; set; } = 1;

        public int AvailableCopies { get; set; } = 1;

        public int PublishedYear { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        // Navigation
        public ICollection<Borrow> Borrows { get; set; } = new List<Borrow>();

    }
}
