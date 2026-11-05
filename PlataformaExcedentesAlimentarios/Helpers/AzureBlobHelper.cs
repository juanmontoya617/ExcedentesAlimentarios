using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace PlataformaExcedentesAlimentarios.API.Helpers;

public class AzureBlobHelper : IAzureBlobHelper
{
    private readonly BlobServiceClient? _blobClient;
    private readonly IWebHostEnvironment _env;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public AzureBlobHelper(IConfiguration configuration, IWebHostEnvironment env, IHttpContextAccessor httpContextAccessor)
    {
        _env = env;
        _httpContextAccessor = httpContextAccessor;

        string? connectionString = configuration.GetConnectionString("AzureStorage");

        if (!string.IsNullOrWhiteSpace(connectionString) && !connectionString.Contains("tu_storage_account"))
        {
            try
            {
                _blobClient = new BlobServiceClient(connectionString);
            }
            catch
            {
                _blobClient = null;
            }
        }
    }

    public async Task<string> UploadBlobAsync(byte[] file, string containerName)
    {
        using MemoryStream stream = new(file);
        return await UploadBlobAsync(stream, containerName);
    }

    public async Task<string> UploadBlobAsync(string imageBase64, string containerName)
    {
        if (string.IsNullOrEmpty(imageBase64))
        {
            return string.Empty;
        }

        try
        {
            if (imageBase64.Contains(','))
            {
                imageBase64 = imageBase64.Split(',')[1];
            }

            byte[] bytes = Convert.FromBase64String(imageBase64);
            using MemoryStream stream = new(bytes);
            return await UploadBlobAsync(stream, containerName);
        }
        catch
        {
            return string.Empty;
        }
    }

    public async Task<string> UploadBlobAsync(Stream stream, string containerName)
    {
        try
        {
            if (_blobClient != null)
            {
                BlobContainerClient containerClient = _blobClient.GetBlobContainerClient(containerName);
                await containerClient.CreateIfNotExistsAsync();
                await containerClient.SetAccessPolicyAsync(PublicAccessType.Blob);

                string fileName = $"{Guid.NewGuid()}.jpg";
                BlobClient blobClient = containerClient.GetBlobClient(fileName);

                if (stream.CanSeek)
                {
                    stream.Position = 0;
                }

                await blobClient.UploadAsync(stream, new BlobHttpHeaders { ContentType = "image/jpeg" });
                return blobClient.Uri.ToString();
            }

            string rootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string folderPath = Path.Combine(rootPath, "images", containerName);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            string localFileName = $"{Guid.NewGuid()}.jpg";
            string filePath = Path.Combine(folderPath, localFileName);

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            using (FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write))
            {
                await stream.CopyToAsync(fileStream);
            }

            var request = _httpContextAccessor.HttpContext?.Request;
            string baseUrl = request != null ? $"{request.Scheme}://{request.Host}" : "https://localhost:7147";

            return $"{baseUrl}/images/{containerName}/{localFileName}";
        }
        catch
        {
            return string.Empty;
        }
    }

    public async Task DeleteBlobAsync(string blobName, string containerName)
    {
        if (string.IsNullOrEmpty(blobName))
        {
            return;
        }

        try
        {
            if (_blobClient != null)
            {
                BlobContainerClient containerClient = _blobClient.GetBlobContainerClient(containerName);
                if (await containerClient.ExistsAsync())
                {
                    BlobClient blobClient = containerClient.GetBlobClient(blobName);
                    await blobClient.DeleteIfExistsAsync();
                }
                return;
            }

            string rootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string folderPath = Path.Combine(rootPath, "images", containerName);
            string filePath = Path.Combine(folderPath, Path.GetFileName(blobName));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
        catch
        {
        }
    }
}