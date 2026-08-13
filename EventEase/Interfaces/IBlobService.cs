using Microsoft.AspNetCore.Http;

namespace EventEase.Interfaces
{
    public interface IBlobService
    {
        Task<string?> UploadFileAsync(IFormFile file, string containerName);
    }
}