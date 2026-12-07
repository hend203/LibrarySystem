using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace LibrarySystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Borrower> Borrowers => Set<Borrower>();
        public DbSet<Loan> Loans => Set<Loan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // كل الـ IEntityTypeConfiguration الموجودة في الـ assembly بتتطبق أوتوماتيك
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Many-to-Many: Book <-> Borrower من خلال Loan
            modelBuilder.Entity<Book>()
                .HasMany(b => b.Borrowers)
                .WithMany(br => br.Books)
                .UsingEntity<Loan>(
                    right => right.HasOne(l => l.Borrower)
                                  .WithMany(br => br.Loans)
                                  .HasForeignKey(l => l.BorrowerId)
                                  .OnDelete(DeleteBehavior.Restrict),
                    left => left.HasOne(l => l.Book)
                                .WithMany(b => b.Loans)
                                .HasForeignKey(l => l.BookId)
                                .OnDelete(DeleteBehavior.Restrict),
                    join =>
                    {
                        join.ToTable("Loans");
                    });
        }
    }
}
