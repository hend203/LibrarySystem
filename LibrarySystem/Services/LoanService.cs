using AutoMapper;
using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class LoanService(
        ILoanRepository repository,
        IBookRepository bookRepository,
        IBorrowerRepository borrowerRepository,
        IMapper mapper) : ILoanService
    {
        public async Task<GenericResult<PaginatedList<GetLoanResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetLoanResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetLoanResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetLoanResponse>>.Success(response);
        }

        public async Task<GenericResult<GetLoanResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdWithDetailsAsync(id);

            if (entity is null)
                return GenericResult<GetLoanResponse>.Failure($"Loan with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetLoanResponse>.Success(mapper.Map<GetLoanResponse>(entity));
        }

        public async Task<GenericResult<GetLoanResponse>> GetByKeyAsync(int bookId, int borrowerId, DateTime loanDate)
        {
            var entity = await repository.GetByKeyAsync(bookId, borrowerId, loanDate);

            if (entity is null)
                return GenericResult<GetLoanResponse>.Failure(
                    $"Loan for book {bookId} and borrower {borrowerId} on {loanDate:yyyy-MM-dd} is not found.",
                    Result.NotFound);

            return GenericResult<GetLoanResponse>.Success(mapper.Map<GetLoanResponse>(entity));
        }

        public async Task<GenericResult<GetLoanResponse>> CreateAsync(CreateLoanRequest request)
        {
            if (!await bookRepository.ExistsAsync(request.BookId))
                return GenericResult<GetLoanResponse>.Failure($"Book with Id = {request.BookId} is not found.", Result.NotFound);

            if (!await borrowerRepository.ExistsAsync(request.BorrowerId))
                return GenericResult<GetLoanResponse>.Failure($"Borrower with Id = {request.BorrowerId} is not found.", Result.NotFound);

            var loanDate = request.LoanDate.Date;
            var returnDate = request.ReturnDate?.Date;

            if (returnDate is not null && returnDate < loanDate)
                return GenericResult<GetLoanResponse>.Failure("Return date cannot be before the loan date.");

            if (await repository.ExistsAsync(request.BookId, request.BorrowerId, loanDate))
                return GenericResult<GetLoanResponse>.Failure("This loan already exists (same book, borrower, and loan date).", Result.Conflict);

            if (await repository.BookIsOnLoanAsync(request.BookId))
                return GenericResult<GetLoanResponse>.Failure("This book is already on loan and has not been returned yet.", Result.Conflict);

            var loan = new Loan
            {
                BookId = request.BookId,
                BorrowerId = request.BorrowerId,
                LoanDate = loanDate,
                ReturnDate = returnDate
            };

            var created = await repository.CreateAsync(loan);
            var withDetails = await repository.GetByIdWithDetailsAsync(created.Id);

            return GenericResult<GetLoanResponse>.Success(mapper.Map<GetLoanResponse>(withDetails ?? created));
        }

        public async Task<GenericResult<GetLoanResponse>> UpdateAsync(int id, UpdateLoanRequest request)
        {
            var entity = await repository.GetByIdWithDetailsAsync(id);

            if (entity is null)
                return GenericResult<GetLoanResponse>.Failure($"Loan with Id = {id} is not found.", Result.NotFound);

            var returnDate = request.ReturnDate?.Date;

            if (returnDate is not null && returnDate < entity.LoanDate.Date)
                return GenericResult<GetLoanResponse>.Failure("Return date cannot be before the loan date.");

            entity.ReturnDate = returnDate;

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetLoanResponse>.Failure("Failed to update the loan.");

            return GenericResult<GetLoanResponse>.Success(mapper.Map<GetLoanResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Loan with Id = {id} is not found.", Result.NotFound);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the loan.");
        }
    }
}
