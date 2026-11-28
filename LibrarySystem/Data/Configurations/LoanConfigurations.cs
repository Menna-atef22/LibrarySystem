using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibrarySystem.Entities;

namespace LibrarySystem.Data.Configurations
{
    /// <summary>
    /// Loan is the join entity of the Many-to-Many between Book and Borrower.
    /// The relationships themselves are mapped in <see cref="BookConfigurations"/>.
    /// </summary>
    public class LoanConfigurations : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.Property(l => l.LoanDate)
                   .IsRequired();

            builder.HasQueryFilter(l => !l.IsDeleted);
        }
    }
}
