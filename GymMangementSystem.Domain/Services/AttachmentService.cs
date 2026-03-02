using GymManagementSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace GymManagementSystem.Domain.Services;

// IWebHostEnvironment machine , wwwroot path
public class AttachmentService(IWebHostEnvironment environment) : IAttachmentService
{
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };
    private const string ImagesFolder = "images";

    public async Task<string?> UploadAsync(IFormFile file, string folderName)
    {
        if (!ValidateFile(file))
            return null;
        // pdf , png , .. PDF => lowercase any country i => ı İ 
        var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!IsAllowedExtension(fileExtension))
        {
            return null;  // Return [] , Result.Fail
        }
        // folderName : members
        var uploadFolderPath = GetUploadFolderPath(folderName);

        // Wwwroot/images/members => Already exist?

        EnsureDirectoryExists(uploadFolderPath);

        // Add File => FormFile
        // Generate Unique File Name ahmed.png, ahmed.png 

        var uniqueFileName = GenerateUniqueFileName(fileExtension);

        // Wwwroot/images/members/uniqueFileName

        var filePath = Path.Combine(uploadFolderPath, uniqueFileName);

        await SaveFileAsync(file, filePath);

        return uniqueFileName;
    }

    public Task<Result> DeleteAsync(string fileName, string folderName)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return Task.FromResult(Result.Fail("File name cannot be empty"));
            }

            var filePath = GetFilePath(fileName, folderName);

            if (!File.Exists(filePath))
            {
                return Task.FromResult(Result.Fail("File not found"));
            }

            File.Delete(filePath);

            return Task.FromResult(Result.Ok("File deleted successfully"));
        }
        catch
        {
            return Task.FromResult(Result.Fail("An error occurred while deleting the file"));
        }
    }

    private static bool ValidateFile(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return false;
        }

        if (file.Length > MaxFileSize)
        {
            return false;
        }

        return true;
    }

    private static bool IsAllowedExtension(string extension)
    {
        return AllowedExtensions.Contains(extension);
    }

    private string GetUploadFolderPath(string folderName)
    {
        return Path.Combine(environment.WebRootPath, ImagesFolder, folderName);
    }

    private string GetFilePath(string fileName, string folderName)
    {
        return Path.Combine(environment.WebRootPath, ImagesFolder, folderName, fileName);
    }

    private static void EnsureDirectoryExists(string directoryPath)
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }
    }

    private static string GenerateUniqueFileName(string extension)
    {
        return $"{Guid.NewGuid()}{extension}";
    }

    private static async Task SaveFileAsync(IFormFile file, string filePath)
    {
        await using var fileStream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(fileStream);
    }
}

