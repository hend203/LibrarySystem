using LibrarySystem.Data;
using LibrarySystem.Data.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Tests;

// قاعدة بيانات في الذاكرة (InMemory) لكل test عشان مفيش SQL Server وقت الاختبارات
public static class TestDatabase
{
    public static LibraryContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor())
            .Options;

        return new LibraryContext(options);
    }
}
