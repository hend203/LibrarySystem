using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    public class LoanRepository : GenericRepository<Loan>, ILoanRepository
    {
        public LoanRepository(LibraryContext dbContext) : base(dbContext)
        {
        }

        public async Task<PaginatedList<Loan>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var query = _dbContext.Loans
                                  .Include(l => l.Book)
                                  .Include(l => l.Borrower)
                                  .AsNoTracking()
                                  .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim();
                query = query.Where(l => l.Book.Title.Contains(term)
                                      || l.Borrower.Name.Contains(term));
            }

            return await ToPaginatedListAsync(query.OrderByDescending(l => l.LoanDate), pageNumber, pageSize);
        }

        public async Task<Loan?> GetByIdWithDetailsAsync(int id)
            => await _dbContext.Loans
                               .Include(l => l.Book)
                               .Include(l => l.Borrower)
                               .FirstOrDefaultAsync(l => l.Id == id);

        public async Task<Loan?> GetByKeyAsync(int bookId, int borrowerId, DateTime loanDate)
            => await _dbContext.Loans
                               .Include(l => l.Book)
                               .Include(l => l.Borrower)
                               .FirstOrDefaultAsync(l => l.BookId == bookId
                                                      && l.BorrowerId == borrowerId
                                                      && l.LoanDate == loanDate.Date);

        public async Task<bool> ExistsAsync(int bookId, int borrowerId, DateTime loanDate, int? excludeId = null)
            => await _dbContext.Loans.AnyAsync(l => l.BookId == bookId
                                                 && l.BorrowerId == borrowerId
                                                 && l.LoanDate == loanDate.Date
                                                 && (excludeId == null || l.Id != excludeId));

        // الكتاب مايتعارش مرتين قبل ما يترجّع
        public async Task<bool> BookIsOnLoanAsync(int bookId, int? excludeId = null)
            => await _dbContext.Loans.AnyAsync(l => l.BookId == bookId
                                                 && l.ReturnDate == null
                                                 && (excludeId == null || l.Id != excludeId));
    }
}
