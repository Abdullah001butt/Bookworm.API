namespace Bookworm.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public string BookImage { get; set; } = string.Empty;
        public int Rating { get; set; }

        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
