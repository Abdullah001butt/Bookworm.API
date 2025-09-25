using Bookworm.Context;
using Bookworm.Domain.Entities;
using Bookworm.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Bookworm.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly BookwormDbContext _context;

        public UserRepository(BookwormDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByEmailAsync(string email) =>
            await _context.Users.AnyAsync(u => u.Email == email);

        public async Task<User?> GetByEmailAsync(string email) =>
            await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        public async Task<User?> GetByIdAsync(Guid id) =>
            await _context.Users.FindAsync(id);
    }
}
