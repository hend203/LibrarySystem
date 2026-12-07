using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public interface IBookRepository : IGenericRepository<Book>
    {
        Task<PaginatedList<Book>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<Book?> GetByIdWithDetailsAsync(int id);
        Task<bool> ExistsAsync(int bookId);
        Task<bool> IsbnExistsAsync(string isbn, int? excludeId = null);
        Task<bool> HasLoansAsync(int bookId);
    }
}
