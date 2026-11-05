namespace PlataformaExcedentesAlimentarios.API.Helpers;

public interface IAzureBlobHelper
{
    Task<string> UploadBlobAsync(byte[] file, string containerName);
    Task<string> UploadBlobAsync(string imageBase64, string containerName);
    Task<string> UploadBlobAsync(Stream stream, string containerName);
    Task DeleteBlobAsync(string blobName, string containerName);
}