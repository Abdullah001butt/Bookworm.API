using Bookworm.Domain.Entities;

namespace Bookworm.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task AddAsync(Book book);
        Task<Book?> GetByIdAsync(Guid id);
        Task<IEnumerable<Book>> GetAllAsync(int page, int limit);
        Task<IEnumerable<Book>> GetByUserAsync(Guid userId);
        Task<int> CountAsync();
        Task DeleteAsync(Book book);
    }
}
