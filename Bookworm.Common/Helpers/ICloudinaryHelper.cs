using Microsoft.AspNetCore.Http;

namespace Bookworm.Common.Helpers
{
    public interface ICloudinaryHelper
    {
        Task<string> UploadImageAsync(IFormFile image);
        Task DeleteImageAsync(string imageUrl);
    }
}
