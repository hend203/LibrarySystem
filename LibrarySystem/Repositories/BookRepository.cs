using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(LibraryContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Book>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Books
                                  .Include(b => b.Author)
                                  .AsNoTracking()
                                  .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(b => b.Title.Contains(term)
                                      || b.ISBN.Contains(term)
                                      || b.Author.Name.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderBy(b => b.Title), pageNumber, pageSize);
        }

        public async Task<Book?> GetByIdWithDetailsAsync(int id)
            => await _dbContext.Books
                               .Include(b => b.Author)
                               .FirstOrDefaultAsync(b => b.Id == id);

        public async Task<bool> ExistsAsync(int bookId)
            => await _dbContext.Books.AnyAsync(b => b.Id == bookId);

        public async Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null)
            => await _dbContext.Books.AnyAsync(b => b.ISBN == isbn && (excludeId == null || b.Id != excludeId));

        public async Task<bool> HasLoansAsync(int bookId)
            => await _dbContext.Loans.AnyAsync(l => l.BookId == bookId);
    }
}
