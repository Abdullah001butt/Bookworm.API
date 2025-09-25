namespace Bookworm.DTO.Books
{
    public class PaginatedBooksDto
    {
        public IEnumerable<BookResponseDto> Books { get; set; } = new List<BookResponseDto>();
        public int CurrentPage { get; set; }
        public int TotalBooks { get; set; }
        public int TotalPages { get; set; }
    }
}
