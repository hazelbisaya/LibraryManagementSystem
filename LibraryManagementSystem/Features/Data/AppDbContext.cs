using LibraryManagementSystem.Features.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Features.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrow> Borrows { get; set; }
        public DbSet<Return> Returns { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User — unique email
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Book → Author
            modelBuilder.Entity<Book>()
                .HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Borrow → User
            modelBuilder.Entity<Borrow>()
                .HasOne(b => b.User)
                .WithMany(u => u.Borrows)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Borrow → Book
            modelBuilder.Entity<Borrow>()
                .HasOne(b => b.Book)
                .WithMany(bk => bk.Borrows)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            // Return → Borrow (one-to-one)
            modelBuilder.Entity<Return>()
                .HasOne(r => r.Borrow)
                .WithOne(b => b.Return)
                .HasForeignKey<Return>(r => r.BorrowId)
                .OnDelete(DeleteBehavior.Restrict);

            // Store enums as strings
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Borrow>()
                .Property(b => b.Status)
                .HasConversion<string>();

            // Decimal precision
            modelBuilder.Entity<Return>()
                .Property(r => r.LateFee)
                .HasColumnType("decimal(18,2)");
        }


    }
}
