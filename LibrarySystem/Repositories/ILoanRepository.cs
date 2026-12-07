using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public interface ILoanRepository : IGenericRepository<Loan>
    {
        Task<PaginatedList<Loan>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<Loan?> GetByIdWithDetailsAsync(int id);
        Task<Loan?> GetByKeyAsync(int bookId, int borrowerId, DateTime loanDate);
        Task<bool> ExistsAsync(int bookId, int borrowerId, DateTime loanDate, int? excludeId = null);
        Task<bool> BookIsOnLoanAsync(int bookId, int? excludeId = null);
    }
}
