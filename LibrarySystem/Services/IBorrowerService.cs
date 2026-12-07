using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public interface IBorrowerService
    {
        Task<GenericResult<PaginatedList<GetBorrowerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetBorrowerResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetBorrowerResponse>> CreateAsync(CreateBorrowerRequest request);
        Task<GenericResult<GetBorrowerResponse>> UpdateAsync(UpdateBorrowerRequest request);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
