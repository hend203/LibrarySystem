using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public interface IBorrowerRepository : IGenericRepository<Borrower>
    {
        Task<PaginatedList<Borrower>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<bool> HasLoansAsync(int borrowerId);
        Task<bool> ExistsAsync(int borrowerId);
    }
}
