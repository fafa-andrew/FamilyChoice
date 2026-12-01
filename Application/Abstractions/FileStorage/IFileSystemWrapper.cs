namespace Application.Abstractions.FileStorage;

public interface IFileSystemWrapper
{
    void CreateDirectory(string path);
    Task CreateFileAsync(string path, Stream content);
    void DeleteFile(string path);
}