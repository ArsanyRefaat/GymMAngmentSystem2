using Microsoft.AspNetCore.Http;

namespace GymManagementSystem.Domain.Interfaces;

public interface IAttachmentService
{
    /// <summary>
    /// Uploads a file to the specified folder
    /// </summary>
    /// <param name="file">The file to upload</param>
    /// <param name="folderName">The folder name within the images directory</param>
    /// <returns>The generated filename on success, null on failure</returns>
    /// folderName is Member
    Task<string?> UploadAsync(IFormFile file, string folderName);

    /// <summary>
    /// Deletes a file from the specified folder
    /// </summary>
    /// <param name="fileName">The name of the file to delete</param>
    /// <param name="folderName">The folder name within the images directory</param>
    /// <returns>Result indicating success or failure</returns>
    Task<Result> DeleteAsync(string fileName, string folderName);
}

