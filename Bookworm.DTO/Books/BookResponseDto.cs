namespace Bookworm.DTO.Books
{
    public class BookResponseDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public string BookImage { get; set; } = string.Empty;
        public int Rating { get; set; }

        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
    }
}
