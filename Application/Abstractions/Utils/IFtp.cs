namespace Application.Abstractions.Utils;

public interface IFtp
{
    Task UploadAsync(string localPath, string remotePath);
    Task Delete(string remotePath);
}