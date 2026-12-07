using System.Text.Json;
using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data
{
    public static class LibraryContextSeeding
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public static async Task SeedAsync(LibraryContext dbContext)
        {
            await SeedAuthorsAsync(dbContext);
            await SeedBorrowersAsync(dbContext);
            await SeedBooksAsync(dbContext);
            await SeedLoansAsync(dbContext);
        }

        private static async Task SeedAuthorsAsync(LibraryContext dbContext)
        {
            if (await dbContext.Authors.AnyAsync())
                return;

            var authors = await ReadAsync<Author>("Authors.json");
            if (authors.Count == 0)
                return;

            await dbContext.Authors.AddRangeAsync(authors);
            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedBorrowersAsync(LibraryContext dbContext)
        {
            if (await dbContext.Borrowers.AnyAsync())
                return;

            var borrowers = await ReadAsync<Borrower>("Borrowers.json");
            if (borrowers.Count == 0)
                return;

            await dbContext.Borrowers.AddRangeAsync(borrowers);
            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedBooksAsync(LibraryContext dbContext)
        {
            if (await dbContext.Books.AnyAsync())
                return;

            var mahfouz = await dbContext.Authors.FirstOrDefaultAsync(a => a.Name == "Naguib Mahfouz");
            var ahdaf = await dbContext.Authors.FirstOrDefaultAsync(a => a.Name == "Ahdaf Soueif");

            if (mahfouz is null || ahdaf is null)
                return;

            await dbContext.Books.AddRangeAsync(
                new Book { Title = "Palace Walk", ISBN = "978-0385264662", AuthorId = mahfouz.Id },
                new Book { Title = "Palace of Desire", ISBN = "978-0385264686", AuthorId = mahfouz.Id },
                new Book { Title = "The Map of Love", ISBN = "978-0385499002", AuthorId = ahdaf.Id });

            await dbContext.SaveChangesAsync();
        }

        private static async Task SeedLoansAsync(LibraryContext dbContext)
        {
            if (await dbContext.Loans.AnyAsync())
                return;

            var palaceWalk = await dbContext.Books.FirstOrDefaultAsync(b => b.Title == "Palace Walk");
            var palaceOfDesire = await dbContext.Books.FirstOrDefaultAsync(b => b.Title == "Palace of Desire");
            var ali = await dbContext.Borrowers.FirstOrDefaultAsync(b => b.Name == "Ali Hassan");
            var sara = await dbContext.Borrowers.FirstOrDefaultAsync(b => b.Name == "Sara Ahmed");

            if (palaceWalk is null || palaceOfDesire is null || ali is null || sara is null)
                return;

            await dbContext.Loans.AddRangeAsync(
                new Loan { BookId = palaceWalk.Id, BorrowerId = ali.Id, LoanDate = new DateTime(2026, 9, 1), ReturnDate = new DateTime(2026, 9, 15) },
                new Loan { BookId = palaceOfDesire.Id, BorrowerId = ali.Id, LoanDate = new DateTime(2026, 10, 1) },
                new Loan { BookId = palaceWalk.Id, BorrowerId = sara.Id, LoanDate = new DateTime(2026, 10, 10) });

            await dbContext.SaveChangesAsync();
        }

        // بيقرأ الملف من مجلد الـ output (Data/Seeding) - مش path ثابت على جهاز معين
        private static async Task<List<T>> ReadAsync<T>(string fileName)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seeding", fileName);

            if (!File.Exists(path))
                return new List<T>();

            var json = await File.ReadAllTextAsync(path);

            return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
        }
    }
}
