using LibrarySystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LibrarySystem.Data.Interceptors
{
    // الحذف المنطقي: أي Remove بيتحول لـ Update ويحط IsDeleted = true
    // والقراءات بتستبعد المحذوف بفضل HasQueryFilter في الـ Configurations
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            ApplySoftDelete(eventData);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ApplySoftDelete(eventData);
            return ValueTask.FromResult(result);
        }

        private static void ApplySoftDelete(DbContextEventData eventData)
        {
            if (eventData.Context is null)
                return;

            foreach (var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry is null || entry.State != EntityState.Deleted || entry.Entity is not BaseEntity entity)
                    continue;

                entry.State = EntityState.Modified;
                entity.IsDeleted = true;
                entity.ModifiedAt = DateTime.UtcNow;
            }
        }
    }
}
