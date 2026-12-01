namespace Application.Abstractions.FileStorage;

public interface IFileStreamReaderWrapper
{
    Task<string> ReadAllTextAsync(string path);
}