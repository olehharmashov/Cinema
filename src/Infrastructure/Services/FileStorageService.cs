using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class FileStorageService(ILogger<FileStorageService> logger) : IFileStorage
{
    public Task<string> UploadAsync(Stream fileStream, string filePath, CancellationToken cancellationToken)
    {
        logger.LogInformation("Stored file at path {FilePath}", filePath);
        return Task.FromResult(filePath);
    }
}
