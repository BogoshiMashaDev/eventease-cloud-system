using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using EventEase.Interfaces;
using Microsoft.AspNetCore.Http;

namespace EventEase.Services
{
    public class BlobService : IBlobService
    {
        private readonly string _connectionString;

        public BlobService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("StorageConnectionString")!;
        }

        public async Task<string?> UploadFileAsync(IFormFile file, string containerName)
        {
            if (file == null || file.Length == 0)
                return null;

            var containerClient = new BlobContainerClient(_connectionString, containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            BlobClient blobClient = containerClient.GetBlobClient(fileName);

            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, overwrite: true);

            return blobClient.Uri.ToString();
        }
    }
}