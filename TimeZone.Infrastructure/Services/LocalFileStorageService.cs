using TimeZone.Application.Interfaces.Services;

namespace TimeZone.Infrastructure.Services;

public class LocalFileStorageService : IFileStorageService
{
    public Task<string> SaveAsync(Stream content, string fileName, string folder)
        => throw new NotImplementedException();

    public Task DeleteAsync(string url)
        => throw new NotImplementedException();
}