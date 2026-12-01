using Application.Abstractions.FileStorage;
using Domain.DI;

namespace Infrastructure.Wrappers;

[AutoRegister]
public class FileStreamReaderWrapper : IFileStreamReaderWrapper
{
    public async Task<string> ReadAllTextAsync(string path)
    {
        using var reader = new StreamReader(path);
        return await reader.ReadToEndAsync();
    }
}