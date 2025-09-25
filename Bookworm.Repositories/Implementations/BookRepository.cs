using Bookworm.Context;
using Bookworm.Domain.Entities;
using Bookworm.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Repositories.Implementations
{
    public class BookRepository : IBookRepository
    {
        private readonly BookwormDbContext _context;

        public BookRepository(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
        }

        public async Task<int> CountAsync() => await _context.Books.CountAsync();

        public async Task DeleteAsync(Book book)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Book>> GetAllAsync(int page, int limit) =>
            await _context.Books
            .Include(b => b.User)
            .OrderByDescending(b => b.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync();

        public async Task<Book?> GetByIdAsync(Guid id) =>
            await _context.Books.Include(b => b.User).FirstOrDefaultAsync(b => b.Id == id);

        public async Task<IEnumerable<Book>> GetByUserAsync(Guid userId) =>
            await _context.Books
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.Id)
            .ToListAsync();
    }
}
