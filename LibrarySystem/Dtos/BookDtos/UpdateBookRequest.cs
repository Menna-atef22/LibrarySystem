namespace LibrarySystem.Dtos.BookDtos
{
    public class UpdateBookRequest
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int AuthorId { get; set; }
    }
}
