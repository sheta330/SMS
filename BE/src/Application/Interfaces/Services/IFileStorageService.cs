namespace SMS.Application.Interfaces.Services;

public interface IFileStorageService
{
    Task<string> SaveAsync(Stream fileStream, string fileName, string contentType, CancellationToken ct = default);
}