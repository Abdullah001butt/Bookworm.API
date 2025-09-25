using Bookworm.Services.Interfaces;

namespace Bookworm.Services.Implementations
{
    public class InMemoryTokenBlacklistService : ITokenBlacklistService
    {
        private readonly HashSet<string> _revokedTokens = new();

        public Task AddAsync(string token)
        {
            _revokedTokens.Add(token);
            return Task.CompletedTask;
        }

        public Task<bool> IsBlacklistedAsync(string token)
        {
            return Task.FromResult(_revokedTokens.Contains(token));
        }
    }
}
