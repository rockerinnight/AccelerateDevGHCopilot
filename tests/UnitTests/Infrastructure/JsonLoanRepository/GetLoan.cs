using Library.ApplicationCore;
using Library.ApplicationCore.Entities;
using Library.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace Library.UnitTests.Infrastructure.JsonLoanRepositoryTests;

public class GetLoanTest
{
    private readonly ILoanRepository _mockLoanRepository;
    private readonly JsonLoanRepository _jsonLoanRepository;
    private readonly IConfiguration _configuration;
    private readonly JsonData _jsonData;

    public GetLoanTest()
    {
        _mockLoanRepository = Substitute.For<ILoanRepository>();

        _configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                { "JsonPaths:Authors", "TestData/Authors.json" },
                { "JsonPaths:Books", "TestData/Books.json" },
                { "JsonPaths:BookItems", "TestData/BookItems.json" },
                { "JsonPaths:Patrons", "TestData/Patrons.json" },
                { "JsonPaths:Loans", "TestData/Loans.json" },
            })
            .Build();

        _jsonData = new JsonData(_configuration);
        _jsonLoanRepository = new JsonLoanRepository(_jsonData);
    }

    private void SeedJsonData(List<Loan> loans)
    {
        _jsonData.Authors = new List<Author>();
        _jsonData.Books = new List<Book>();
        _jsonData.BookItems = new List<BookItem>();
        _jsonData.Patrons = new List<Patron>();
        _jsonData.Loans = loans;
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns loan by ID")]
    public async Task GetLoan_ReturnsLoanById()
    {
        // Arrange
        var expectedLoanId = 1;
        SeedJsonData(new List<Loan>
        {
            new Loan
            {
                Id = expectedLoanId,
                BookItemId = 17,
                PatronId = 22,
                LoanDate = DateTime.Parse("2023-12-08T00:40:43.1808862"),
                DueDate = DateTime.Parse("2023-12-22T00:40:43.1808862"),
                ReturnDate = null,
            },
        });

        // Act
        var actualLoan = await _jsonLoanRepository.GetLoan(expectedLoanId);

        // Assert
        Assert.NotNull(actualLoan);
        Assert.Equal(expectedLoanId, actualLoan!.Id);
    }

    [Fact(DisplayName = "JsonLoanRepository.GetLoan: Returns null for non-existent ID")]
    public async Task GetLoan_ReturnsNullForNonExistentId()
    {
        // Arrange
        var nonExistentLoanId = 999;
        SeedJsonData(new List<Loan>
        {
            new Loan
            {
                Id = 1,
                BookItemId = 17,
                PatronId = 22,
                LoanDate = DateTime.Parse("2023-12-08T00:40:43.1808862"),
                DueDate = DateTime.Parse("2023-12-22T00:40:43.1808862"),
                ReturnDate = null,
            },
        });

        // Act
        var actualLoan = await _jsonLoanRepository.GetLoan(nonExistentLoanId);

        // Assert
        Assert.Null(actualLoan);
    }
}