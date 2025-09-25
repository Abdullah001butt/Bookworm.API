namespace Bookworm.Services.Interfaces
{
    public interface ITokenBlacklistService
    {
        Task AddAsync(string token);
        Task<bool> IsBlacklistedAsync(string token);
    }
}
