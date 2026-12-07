using AutoMapper;
using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Entities;
using LibrarySystem.Repositories;
using LibrarySystem.Results;

namespace LibrarySystem.Services
{
    public class BookService(
        IBookRepository repository,
        IAuthorRepository authorRepository,
        IMapper mapper) : IBookService
    {
        public async Task<GenericResult<PaginatedList<GetBookResponse>>> GetAllAsync(int pageNumber, int pageSize, string? searchTerm)
        {
            var list = await repository.GetAllAsync(pageNumber, pageSize, searchTerm);

            var response = new PaginatedList<GetBookResponse>
            {
                PageNumber = list.PageNumber,
                PageSize = list.PageSize,
                TotalRecords = list.TotalRecords,
                TotalPages = list.TotalPages,
                Data = mapper.Map<List<GetBookResponse>>(list.Data)
            };

            return GenericResult<PaginatedList<GetBookResponse>>.Success(response);
        }

        public async Task<GenericResult<GetBookResponse>> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdWithDetailsAsync(id);

            if (entity is null)
                return GenericResult<GetBookResponse>.Failure($"Book with Id = {id} is not found.", Result.NotFound);

            return GenericResult<GetBookResponse>.Success(mapper.Map<GetBookResponse>(entity));
        }

        public async Task<GenericResult<GetBookResponse>> CreateAsync(CreateBookRequest request)
        {
            if (!await authorRepository.ExistsAsync(request.AuthorId))
                return GenericResult<GetBookResponse>.Failure($"Author with Id = {request.AuthorId} is not found.", Result.NotFound);

            var isbn = request.ISBN.Trim();

            if (await repository.IsbnExistsAsync(isbn))
                return GenericResult<GetBookResponse>.Failure("A book with the same ISBN already exists.", Result.Conflict);

            var book = new Book
            {
                Title = request.Title.Trim(),
                ISBN = isbn,
                AuthorId = request.AuthorId
            };

            var created = await repository.CreateAsync(book);
            var withDetails = await repository.GetByIdWithDetailsAsync(created.Id);

            return GenericResult<GetBookResponse>.Success(mapper.Map<GetBookResponse>(withDetails ?? created));
        }

        public async Task<GenericResult<GetBookResponse>> UpdateAsync(UpdateBookRequest request)
        {
            var entity = await repository.GetByIdWithDetailsAsync(request.Id);

            if (entity is null)
                return GenericResult<GetBookResponse>.Failure($"Book with Id = {request.Id} is not found.", Result.NotFound);

            if (!await authorRepository.ExistsAsync(request.AuthorId))
                return GenericResult<GetBookResponse>.Failure($"Author with Id = {request.AuthorId} is not found.", Result.NotFound);

            var isbn = request.ISBN.Trim();

            if (await repository.IsbnExistsAsync(isbn, excludeId: request.Id))
                return GenericResult<GetBookResponse>.Failure("A book with the same ISBN already exists.", Result.Conflict);

            entity.Title = request.Title.Trim();
            entity.ISBN = isbn;
            entity.AuthorId = request.AuthorId;

            var isUpdated = await repository.UpdateAsync(entity);

            if (!isUpdated)
                return GenericResult<GetBookResponse>.Failure("Failed to update the book.");

            return GenericResult<GetBookResponse>.Success(mapper.Map<GetBookResponse>(entity));
        }

        public async Task<GenericResult<bool>> DeleteAsync(int id)
        {
            var entity = await repository.GetByIdAsync(id);

            if (entity is null)
                return GenericResult<bool>.Failure($"Book with Id = {id} is not found.", Result.NotFound);

            if (await repository.HasLoansAsync(id))
                return GenericResult<bool>.Failure("Cannot delete a book that has loan records.", Result.Conflict);

            var isDeleted = await repository.DeleteAsync(id);

            return isDeleted
                ? GenericResult<bool>.Success(true)
                : GenericResult<bool>.Failure("Failed to delete the book.");
        }
    }
}
