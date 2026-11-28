using LibrarySystem.Entities;
using Xunit;

namespace LibrarySystem.Tests;

public class EntitiesTests
{
    [Fact]
    public void NewEntity_IsNotDeletedByDefault()
    {
        var book = new Book();

        Assert.False(book.IsDeleted);
        Assert.Null(book.CreatedAt);
    }

    [Fact]
    public void Loan_ConnectsBookAndBorrower_AndStartsUnreturned()
    {
        var book = new Book { Title = "1984", ISBN = "978-0451524935" };
        var borrower = new Borrower { Name = "Ahmed Ali" };

        var loan = new Loan
        {
            Book = book,
            Borrower = borrower,
            LoanDate = new DateTime(2026, 11, 1)
        };

        book.Loans.Add(loan);
        borrower.Loans.Add(loan);

        Assert.Same(book, loan.Book);
        Assert.Same(borrower, loan.Borrower);
        Assert.Null(loan.ReturnDate);
        Assert.Single(book.Loans);
        Assert.Single(borrower.Loans);
    }

    [Fact]
    public void Author_CanOwnManyBooks()
    {
        var author = new Author { Name = "George Orwell" };

        author.Books.Add(new Book { Title = "1984" });
        author.Books.Add(new Book { Title = "Animal Farm" });

        Assert.Equal(2, author.Books.Count);
    }
}
