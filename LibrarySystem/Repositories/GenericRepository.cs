using LibrarySystem.Data;
using LibrarySystem.Entities;
using LibrarySystem.Results;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly LibraryContext _dbContext;

        public GenericRepository(LibraryContext dbContext)
            => _dbContext = dbContext;

        public async Task<IEnumerable<T>> GetAllAsync()
            => await _dbContext.Set<T>().AsNoTracking().ToListAsync();

        public async Task<T?> GetByIdAsync(int id)
            => await _dbContext.Set<T>().FindAsync(id);

        public async Task<T> CreateAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            var model = await GetByIdAsync(entity.Id);

            if (model is null)
                return false;

            _dbContext.Set<T>().Update(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);

            if (entity is null)
                return false;

            // Remove بيتحول لـ Update + IsDeleted = true عن طريق SoftDeleteInterceptor
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        // Helper مشترك للـ Pagination
        protected static async Task<PaginatedList<T>> ToPaginatedListAsync(IQueryable<T> query, int pageNumber, int pageSize)
        {
            if (pageNumber < 1)
                pageNumber = 1;

            if (pageSize < 1)
                pageSize = 10;

            var paginatedList = new PaginatedList<T> { PageNumber = pageNumber };
            pageSize = paginatedList.PageSize = pageSize; // بيقلّم لأقصى 20

            var totalCount = await query.CountAsync();

            paginatedList.TotalRecords = totalCount;
            paginatedList.TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            paginatedList.Data = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return paginatedList;
        }
    }
}
