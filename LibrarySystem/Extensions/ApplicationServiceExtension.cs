using LibrarySystem.Data;
using LibrarySystem.Data.Interceptors;
using LibrarySystem.Entities;
using LibrarySystem.Filters;
using LibrarySystem.Helper;
using LibrarySystem.Middlewares;
using LibrarySystem.Repositories;
using LibrarySystem.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

namespace LibrarySystem.Extensions
{
    public static class ApplicationServiceExtension
    {
        public const string CorsPolicyName = "ConfigurationOrigins";

        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Swagger + OpenAPI
            services.AddOpenApi();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your JWT token. Swagger will add the Bearer prefix."
                });

                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });
            #endregion

            #region Filters (بتتطبق على كل الـ actions)
            services.Configure<MvcOptions>(options =>
            {
                options.Filters.Add<ActionExecutionLoggingFilter>();
                options.Filters.Add<ActionTimingFilter>();
                options.Filters.Add<ExceptionHandlingFilter>();
            });
            #endregion

            #region DbContext + Interceptors (Soft Delete + Audit)
            services.AddDbContext<LibraryContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection"))
                       .AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor()));
            #endregion

            #region AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<AuthorProfile>();
                cfg.AddProfile<BookProfile>();
                cfg.AddProfile<BorrowerProfile>();
                cfg.AddProfile<LoanProfile>();
            });
            #endregion

            #region Repositories + Services (Dependency Injection)
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IAuthorRepository, AuthorRepository>();
            services.AddScoped<IBookRepository, BookRepository>();
            services.AddScoped<IBorrowerRepository, BorrowerRepository>();
            services.AddScoped<ILoanRepository, LoanRepository>();

            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IBorrowerService, BorrowerService>();
            services.AddScoped<ILoanService, LoanService>();
            #endregion

            #region Middlewares
            // RequestIdHeaderMiddleware بيطبّق IMiddleware فلازم يتسجل في الـ DI
            // أما RateLimitingMiddleware فبيتبني عن طريق UseMiddleware مباشرة
            services.AddTransient<RequestIdHeaderMiddleware>();
            #endregion

            #region Filters (DI registration)
            services.AddScoped<ActionExecutionLoggingFilter>();
            services.AddScoped<ActionTimingFilter>();
            services.AddScoped<ExceptionHandlingFilter>();
            #endregion

            #region Identity + JWT
            services.AddDbContext<AuthenticationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("AuthenticationConnection")));

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<AuthenticationDbContext>()
                .AddDefaultTokenProviders();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                });

            services.AddScoped<IJwtService, JwtService>();
            #endregion

            #region CORS
            var corsOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

            services.AddCors(options =>
                options.AddPolicy(CorsPolicyName, policy =>
                {
                    if (corsOrigins.Length > 0)
                        policy.WithOrigins(corsOrigins).AllowAnyMethod().AllowAnyHeader();
                    else
                        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                }));
            #endregion

            return services;
        }
    }
}
