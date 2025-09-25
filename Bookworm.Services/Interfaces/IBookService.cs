using Bookworm.DTO.Books;
using Microsoft.AspNetCore.Http;

namespace Bookworm.Services.Interfaces
{
    public interface IBookService
    {
        Task<BookResponseDto> CreateBookAsync(BookCreateDto dto, IFormFile image, Guid userId);
        Task<PaginatedBooksDto> GetAllBooksAsync(int page, int limit);
        Task<IEnumerable<BookResponseDto>> GetUserBooksAsync(Guid userId);
        Task<bool> DeleteBookAsync(Guid bookId, Guid userId);
    }
}
