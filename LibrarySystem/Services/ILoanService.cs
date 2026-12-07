using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public interface ILoanService
    {
        Task<GenericResult<PaginatedList<GetLoanResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm);
        Task<GenericResult<GetLoanResponse>> GetByIdAsync(int id);
        Task<GenericResult<GetLoanResponse>> GetByKeyAsync(int bookId, int borrowerId, DateTime loanDate);
        Task<GenericResult<GetLoanResponse>> CreateAsync(CreateLoanRequest request);
        Task<GenericResult<GetLoanResponse>> UpdateAsync(int id, UpdateLoanRequest request);
        Task<GenericResult<bool>> DeleteAsync(int id);
    }
}
