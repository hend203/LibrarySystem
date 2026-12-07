using AutoMapper;
using LibrarySystem.Dtos.BorrowerDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class BorrowerService(IBorrowerRepository repository, IMapper mapper) : IBorrowerService
    {
        public async Task<GenericResult<PaginatedList<GetBorrowerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetBorrowerResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetBorrowerResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetBorrowerResponse>>.Success(response);
        }

        public async Task<GenericResult<GetBorrowerResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<GetBorrowerResponse>.Failure($"Borrower with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetBorrowerResponse>.Success(mapper.Map<GetBorrowerResponse>(entity));
        }

        public async Task<GenericResult<GetBorrowerResponse>> CreateAsync(CreateBorrowerRequest request)
        {
            if (request.MembershipDate.Date > DateTime.UtcNow.Date)
                return GenericResult<GetBorrowerResponse>.Failure("Membership date cannot be in the future.");

            var borrower = new Borrower
            {
                Name = request.Name.Trim(),
                MembershipDate = request.MembershipDate.Date
            };

            var created = await repository.CreateAsync(borrower);

            return GenericResult<GetBorrowerResponse>.Success(mapper.Map<GetBorrowerResponse>(created));
        }

        public async Task<GenericResult<GetBorrowerResponse>> UpdateAsync(UpdateBorrowerRequest request)
        {
            var entity = await repository.GetByIdAsync(request.Id);

            if (entity is null)
                return GenericResult<GetBorrowerResponse>.Failure($"Borrower with Id = {request.Id} is not found.", Result.NotFound);

            if (request.MembershipDate.Date > DateTime.UtcNow.Date)
                return GenericResult<GetBorrowerResponse>.Failure("Membership date cannot be in the future.");

            entity.Name = request.Name.Trim();
            entity.MembershipDate = request.MembershipDate.Date;

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetBorrowerResponse>.Failure("Failed to update the borrower.");

            return GenericResult<GetBorrowerResponse>.Success(mapper.Map<GetBorrowerResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Borrower with Id = {id} is not found.", Result.NotFound);

            if (await repository.HasLoansAsync(id))
                return GenericResult<bool>.Failure("Cannot delete a borrower who has loan records.", Result.Conflict);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the borrower.");
        }
    }
}
