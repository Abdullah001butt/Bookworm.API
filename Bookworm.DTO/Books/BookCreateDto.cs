namespace Bookworm.DTO.Books
{
    public class BookCreateDto
    {
        public string Title { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public int Rating { get; set; }
    }
}
