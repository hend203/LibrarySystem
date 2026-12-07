using LibrarySystem.Data;
using LibrarySystem.Extensions;
using LibrarySystem.Middlewares;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // Dependency Injection (IoC) - كل الـ services والـ DbContexts والـ Identity والـ JWT
            builder.Services.AddServices(builder.Configuration);

            var app = builder.Build();

            #region Seeding + Automatic Migration
            // أول ما التطبيق يقوم: يطبّق الـ migrations على قاعدتين البيانات (التطبيق + الـ Identity)
            // وبعدها يزرع البيانات الأولية من ملفات JSON
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var loggerFactory = services.GetRequiredService<ILoggerFactory>();
                try
                {
                    var dbContext = services.GetRequiredService<LibraryContext>();
                    await dbContext.Database.MigrateAsync();
                    await LibraryContextSeeding.SeedAsync(dbContext);

                    var authContext = services.GetRequiredService<AuthenticationDbContext>();
                    await authContext.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    var logger = loggerFactory.CreateLogger<Program>();
                    logger.LogError(ex, "Database migration or seeding failed. Check the connection strings in appsettings.json.");
                }
            }
            #endregion

            #region Middlewares
            app.UseMiddleware<ExceptionHandlingMiddleware>();
            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            app.UseMiddleware<RateLimitingMiddleware>();
            #endregion

            // Swagger شغّال دايماً (مش بس في Development) عشان تجربيه بسهولة
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseCors(ApplicationServiceExtension.CorsPolicyName);

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
