using AutoMapper;
using LibrarySystem.Data;
using LibrarySystem.Dtos.BookDtos;
using LibrarySystem.Entities;
using LibrarySystem.Helper;
using LibrarySystem.Repositories;
using LibrarySystem.Results;
using LibrarySystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LibrarySystem.Tests;

public class BookServiceTests
{
    private static IMapper CreateMapper()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<AuthorProfile>();
            cfg.AddProfile<BookProfile>();
            cfg.AddProfile<BorrowerProfile>();
            cfg.AddProfile<LoanProfile>();
        });
        return services.BuildServiceProvider().GetRequiredService<IMapper>();
    }

    private static BookService CreateService(LibraryContext context)
        => new BookService(new BookRepository(context), new AuthorRepository(context), CreateMapper());

    private static async Task<Author> SeedAuthorAsync(LibraryContext context)
    {
        var author = new Author { Name = "Naguib Mahfouz", BirthDate = new DateTime(1911, 12, 11) };
        context.Authors.Add(author);
        await context.SaveChangesAsync();
        return author;
    }

    [Fact]
    public async Task CreateAsync_AddsBookWithAuthorName()
    {
        using var context = TestDatabase.CreateContext();
        var author = await SeedAuthorAsync(context);
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreateBookRequest
        {
            Title = "Palace Walk",
            ISBN = "978-0385264662",
            AuthorId = author.Id
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("Naguib Mahfouz", result.Value.AuthorName);
        Assert.NotNull(result.Value.CreatedAt);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateIsbn()
    {
        using var context = TestDatabase.CreateContext();
        var author = await SeedAuthorAsync(context);
        var service = CreateService(context);

        var request = new CreateBookRequest { Title = "Palace Walk", ISBN = "978-0385264662", AuthorId = author.Id };
        await service.CreateAsync(request);
        var second = await service.CreateAsync(new CreateBookRequest { Title = "Another Book", ISBN = "978-0385264662", AuthorId = author.Id });

        Assert.True(second.IsFailure);
        Assert.Equal(Result.Conflict, second.ErrorCode);
        Assert.Equal(1, await context.Books.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_ReturnsNotFoundWhenAuthorDoesNotExist()
    {
        using var context = TestDatabase.CreateContext();
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreateBookRequest { Title = "Orphan", ISBN = "111", AuthorId = 999 });

        Assert.True(result.IsFailure);
        Assert.Equal(Result.NotFound, result.ErrorCode);
    }

    [Fact]
    public async Task DeleteAsync_RejectsBookThatHasLoans()
    {
        using var context = TestDatabase.CreateContext();
        var author = await SeedAuthorAsync(context);
        var service = CreateService(context);

        var book = await service.CreateAsync(new CreateBookRequest { Title = "Palace Walk", ISBN = "978-0385264662", AuthorId = author.Id });
        var borrower = new Borrower { Name = "Ali Hassan", MembershipDate = new DateTime(2024, 1, 15) };
        context.Borrowers.Add(borrower);
        await context.SaveChangesAsync();

        context.Loans.Add(new Loan { BookId = book.Value.Id, BorrowerId = borrower.Id, LoanDate = new DateTime(2026, 9, 1) });
        await context.SaveChangesAsync();

        var result = await service.DeleteAsync(book.Value.Id);

        Assert.True(result.IsFailure);
        Assert.Equal(Result.Conflict, result.ErrorCode);
    }

    [Fact]
    public async Task GetAllAsync_PaginatesAndSearchesByAuthorName()
    {
        using var context = TestDatabase.CreateContext();
        var author = await SeedAuthorAsync(context);
        var service = CreateService(context);

        await service.CreateAsync(new CreateBookRequest { Title = "Palace Walk", ISBN = "111", AuthorId = author.Id });
        await service.CreateAsync(new CreateBookRequest { Title = "Palace of Desire", ISBN = "222", AuthorId = author.Id });

        var page = await service.GetAllAsync(1, 1, null);
        Assert.Single(page.Value.Data!);
        Assert.Equal(2, page.Value.TotalRecords);
        Assert.Equal(2, page.Value.TotalPages);

        var search = await service.GetAllAsync(1, 10, "Mahfouz");
        Assert.Equal(2, search.Value.TotalRecords);
    }
}
