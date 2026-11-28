namespace LibrarySystem.Dtos.AuthorDtos
{
    public class UpdateAuthorRequest
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
    }
}
