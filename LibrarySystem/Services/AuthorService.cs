using AutoMapper;
using LibrarySystem.Dtos.AuthorDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class AuthorService(IAuthorRepository repository, IMapper mapper) : IAuthorService
    {
        public async Task<GenericResult<PaginatedList<GetAuthorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetAuthorResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetAuthorResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetAuthorResponse>>.Success(response);
        }

        public async Task<GenericResult<GetAuthorResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<GetAuthorResponse>.Failure($"Author with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetAuthorResponse>.Success(mapper.Map<GetAuthorResponse>(entity));
        }

        public async Task<GenericResult<GetAuthorResponse>> CreateAsync(CreateAuthorRequest request)
        {
            if (request.BirthDate.Date > DateTime.UtcNow.Date)
                return GenericResult<GetAuthorResponse>.Failure("Birth date cannot be in the future.");

            var author = new Author
            {
                Name = request.Name.Trim(),
                BirthDate = request.BirthDate.Date
            };

            var created = await repository.CreateAsync(author);

            return GenericResult<GetAuthorResponse>.Success(mapper.Map<GetAuthorResponse>(created));
        }

        public async Task<GenericResult<GetAuthorResponse>> UpdateAsync(UpdateAuthorRequest request)
        {
            var entity = await repository.GetByIdAsync(request.Id);

            if (entity is null)
                return GenericResult<GetAuthorResponse>.Failure($"Author with Id = {request.Id} is not found.", Result.NotFound);

            if (request.BirthDate.Date > DateTime.UtcNow.Date)
                return GenericResult<GetAuthorResponse>.Failure("Birth date cannot be in the future.");

            entity.Name = request.Name.Trim();
            entity.BirthDate = request.BirthDate.Date;

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetAuthorResponse>.Failure("Failed to update the author.");

            return GenericResult<GetAuthorResponse>.Success(mapper.Map<GetAuthorResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Author with Id = {id} is not found.", Result.NotFound);

            if (await repository.HasBooksAsync(id))
                return GenericResult<bool>.Failure("Cannot delete an author who has books. Delete or reassign the books first.", Result.Conflict);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the author.");
        }
    }
}
