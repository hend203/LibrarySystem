using LibrarySystem.Entities;
using LibrarySystem.Results;

namespace LibrarySystem.Repositories
{
    public interface IAuthorRepository : IGenericRepository<Author>
    {
        Task<PaginatedList<Author>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<bool> HasBooksAsync(int authorId);
        Task<bool> ExistsAsync(int authorId);
    }
}
