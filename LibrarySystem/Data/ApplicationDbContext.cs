using Microsoft.EntityFrameworkCore;
using LibrarySystem.Entities;

namespace LibrarySystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // One-to-Many: Author -> Books
            modelBuilder.Entity<Book>()
                        .HasOne(b => b.Author)
                        .WithMany(a => a.Books)
                        .HasForeignKey(b => b.AuthorId);

            // Many-to-Many: Book <-> Borrower through Loan
            modelBuilder.Entity<Book>()
                        .HasMany(b => b.Borrowers)
                        .WithMany(br => br.Books)
                        .UsingEntity<Loan>(
                            right => right.HasOne(l => l.Borrower)
                                          .WithMany(br => br.Loans)
                                          .HasForeignKey(l => l.BorrowerId),
                            left => left.HasOne(l => l.Book)
                                        .WithMany(b => b.Loans)
                                        .HasForeignKey(l => l.BookId));
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }
        public DbSet<Loan> Loans { get; set; }
    }
}
