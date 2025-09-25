namespace Bookworm.Common.Helpers
{
    public interface IJwtHelper
    {
        string GenerateToken(Guid userId);
    }
}
