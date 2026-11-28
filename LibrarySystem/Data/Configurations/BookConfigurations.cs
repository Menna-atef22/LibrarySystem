using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibrarySystem.Entities;

namespace LibrarySystem.Data.Configurations
{
    public class BookConfigurations : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(b => b.ISBN)
                   .IsRequired()
                   .HasMaxLength(20);

            // ISBN must be unique among non-deleted books (soft-deleted rows don't block re-use)
            builder.HasIndex(b => b.ISBN)
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");

            // One-to-Many: Author -> Books
            builder.HasOne(b => b.Author)
                   .WithMany(a => a.Books)
                   .HasForeignKey(b => b.AuthorId);

            // Many-to-Many: Book <-> Borrower through Loan
            builder.HasMany(b => b.Borrowers)
                   .WithMany(br => br.Books)
                   .UsingEntity<Loan>(
                       right => right.HasOne(l => l.Borrower)
                                     .WithMany(br => br.Loans)
                                     .HasForeignKey(l => l.BorrowerId),
                       left => left.HasOne(l => l.Book)
                                   .WithMany(b => b.Loans)
                                   .HasForeignKey(l => l.BookId));

            builder.HasQueryFilter(b => !b.IsDeleted);
        }
    }
}
