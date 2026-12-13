namespace Application.Common.Interfaces.Services;

public interface IFileStorage
{
    Task<string> UploadAsync(Stream fileStream, string filePath, CancellationToken cancellationToken);
}
