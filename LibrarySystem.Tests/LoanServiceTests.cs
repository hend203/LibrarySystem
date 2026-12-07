using AutoMapper;
using LibrarySystem.Data;
using LibrarySystem.Dtos.LoanDtos;
using LibrarySystem.Entities;
using LibrarySystem.Helper;
using LibrarySystem.Repositories;
using LibrarySystem.Results;
using LibrarySystem.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LibrarySystem.Tests;

public class LoanServiceTests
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

    private static LoanService CreateService(LibraryContext context)
        => new LoanService(
            new LoanRepository(context),
            new BookRepository(context),
            new BorrowerRepository(context),
            CreateMapper());

    private static async Task<(Book book, Borrower borrower)> SeedAsync(LibraryContext context)
    {
        var author = new Author { Name = "Naguib Mahfouz", BirthDate = new DateTime(1911, 12, 11) };
        context.Authors.Add(author);
        await context.SaveChangesAsync();

        var book = new Book { Title = "Palace Walk", ISBN = "978-0385264662", AuthorId = author.Id };
        var borrower = new Borrower { Name = "Ali Hassan", MembershipDate = new DateTime(2024, 1, 15) };
        context.AddRange(book, borrower);
        await context.SaveChangesAsync();

        return (book, borrower);
    }

    [Fact]
    public async Task CreateAsync_AddsLoanWithBookTitleAndBorrowerName()
    {
        using var context = TestDatabase.CreateContext();
        var (book, borrower) = await SeedAsync(context);
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreateLoanRequest
        {
            BookId = book.Id,
            BorrowerId = borrower.Id,
            LoanDate = new DateTime(2026, 9, 1)
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("Palace Walk", result.Value.BookTitle);
        Assert.Equal("Ali Hassan", result.Value.BorrowerName);
        Assert.Null(result.Value.ReturnDate);
    }

    [Fact]
    public async Task CreateAsync_RejectsBorrowingABookThatIsNotReturnedYet()
    {
        using var context = TestDatabase.CreateContext();
        var (book, borrower) = await SeedAsync(context);

        var otherBorrower = new Borrower { Name = "Sara Ahmed", MembershipDate = new DateTime(2025, 3, 2) };
        context.Borrowers.Add(otherBorrower);
        await context.SaveChangesAsync();

        var service = CreateService(context);

        await service.CreateAsync(new CreateLoanRequest { BookId = book.Id, BorrowerId = borrower.Id, LoanDate = new DateTime(2026, 9, 1) });
        var second = await service.CreateAsync(new CreateLoanRequest { BookId = book.Id, BorrowerId = otherBorrower.Id, LoanDate = new DateTime(2026, 10, 10) });

        Assert.True(second.IsFailure);
        Assert.Equal(Result.Conflict, second.ErrorCode);
        Assert.Contains("already on loan", second.Error);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateLoan()
    {
        using var context = TestDatabase.CreateContext();
        var (book, borrower) = await SeedAsync(context);
        var service = CreateService(context);

        var request = new CreateLoanRequest { BookId = book.Id, BorrowerId = borrower.Id, LoanDate = new DateTime(2026, 9, 1) };
        await service.CreateAsync(request);
        var second = await service.CreateAsync(request);

        Assert.True(second.IsFailure);
        Assert.Equal(Result.Conflict, second.ErrorCode);
        Assert.Equal(1, await context.Loans.CountAsync());
    }

    [Fact]
    public async Task CreateAsync_RejectsReturnDateBeforeLoanDate()
    {
        using var context = TestDatabase.CreateContext();
        var (book, borrower) = await SeedAsync(context);
        var service = CreateService(context);

        var result = await service.CreateAsync(new CreateLoanRequest
        {
            BookId = book.Id,
            BorrowerId = borrower.Id,
            LoanDate = new DateTime(2026, 9, 10),
            ReturnDate = new DateTime(2026, 9, 1)
        });

        Assert.True(result.IsFailure);
        Assert.Equal(Result.Validation, result.ErrorCode);
    }

    [Fact]
    public async Task UpdateAsync_SetsReturnDate()
    {
        using var context = TestDatabase.CreateContext();
        var (book, borrower) = await SeedAsync(context);
        var service = CreateService(context);

        var created = await service.CreateAsync(new CreateLoanRequest
        {
            BookId = book.Id,
            BorrowerId = borrower.Id,
            LoanDate = new DateTime(2026, 9, 1)
        });

        var returned = await service.UpdateAsync(created.Value.Id, new UpdateLoanRequest { ReturnDate = new DateTime(2026, 9, 15) });

        Assert.True(returned.IsSuccess);
        Assert.Equal(new DateTime(2026, 9, 15), returned.Value.ReturnDate);
    }

    [Fact]
    public void MappingProfiles_AreValid()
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

        var mapper = services.BuildServiceProvider().GetRequiredService<IMapper>();
        mapper.ConfigurationProvider.AssertConfigurationIsValid();
    }
}
