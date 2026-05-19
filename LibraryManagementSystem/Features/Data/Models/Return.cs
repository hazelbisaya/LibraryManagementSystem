using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Features.Data.Models
{
    public class Return
    {

        public int Id { get; set; }

        public DateTime ReturnDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string? Condition { get; set; } // Good, Damaged, Lost

        [MaxLength(500)]
        public string? Remarks { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LateFee { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Foreign Key (one-to-one with Borrow)
        public int BorrowId { get; set; }
        public Borrow Borrow { get; set; } = null!;

    }
}
