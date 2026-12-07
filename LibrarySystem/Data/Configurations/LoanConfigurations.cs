using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibrarySystem.Data.Configurations
{
    public class LoanConfigurations : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.Property(l => l.LoanDate)
                   .HasColumnType("date");

            builder.Property(l => l.ReturnDate)
                   .HasColumnType("date");

            // نفس الكتاب + نفس المستعير + نفس تاريخ الاستعارة = سجل واحد بس
            builder.HasIndex(l => new { l.BookId, l.BorrowerId, l.LoanDate })
                   .IsUnique()
                   .HasFilter("[IsDeleted] = 0");

            builder.HasQueryFilter(l => !l.IsDeleted);
        }
    }
}
