using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
    {
        public AuthorRepository(LibraryContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Author>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Authors.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(a => a.Name.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderBy(a => a.Name), pageNumber, pageSize);
        }

        public async Task<bool> HasBooksAsync(int authorId)
            => await _dbContext.Books.AnyAsync(b => b.AuthorId == authorId);

        public async Task<bool> ExistsAsync(int authorId)
            => await _dbContext.Authors.AnyAsync(a => a.Id == authorId);
    }
}
