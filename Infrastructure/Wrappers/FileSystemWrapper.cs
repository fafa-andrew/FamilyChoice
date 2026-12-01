using Application.Abstractions.FileStorage;
using Domain.DI;

namespace Infrastructure.Wrappers;

[AutoRegister]
public class FileSystemWrapper : IFileSystemWrapper
{
    public void CreateDirectory(string path)
    {
        if (!Directory.Exists(path)) Directory.CreateDirectory(path);
    }

    public async Task CreateFileAsync(string path, Stream content)
    {
        await using var fileStream = new FileStream(path, FileMode.Create, FileAccess.Write);
        await content.CopyToAsync(fileStream);
    }

    public void DeleteFile(string path)
    {
        if (File.Exists(path)) File.Delete(path);
    } 
}