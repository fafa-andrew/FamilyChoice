using Microsoft.AspNetCore.Http;

namespace Application.Abstractions.FileStorage;

public interface IFileOperations
{
    Task<string> UploadFileAsync(IFormFile file, string directory);
    void DeleteFile(string filePath);
    string GetLeaseDocWebPath(string fileName);
    string GetMaintenanceWebPath(string fileName);

    string GetMaintenanceRoot();
    string GetLeaseRoot();
    string GetUploadsRoot();
}