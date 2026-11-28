namespace LibrarySystem.Entities
{
    /// <summary>
    /// Join entity for the Many-to-Many relationship between Book and Borrower.
    /// It has its own Id so the same borrower can borrow the same book more than once.
    /// </summary>
    public class Loan : BaseEntity
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int BorrowerId { get; set; }
        public Borrower Borrower { get; set; } = null!;

        public DateTime LoanDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
