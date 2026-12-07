using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    public class BorrowerRepository : GenericRepository<Borrower>, IBorrowerRepository
    {
        public BorrowerRepository(LibraryContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Borrower>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Borrowers.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(b => b.Name.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderBy(b => b.Name), pageNumber, pageSize);
        }

        public async Task<bool> HasLoansAsync(int borrowerId)
            => await _dbContext.Loans.AnyAsync(l => l.BorrowerId == borrowerId);

        public async Task<bool> ExistsAsync(int borrowerId)
            => await _dbContext.Borrowers.AnyAsync(b => b.Id == borrowerId);
    }
}
