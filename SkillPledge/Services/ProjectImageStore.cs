namespace SkillPledge.Services;

// Stores one optional picture per project as a file: wwwroot/uploads/projects/{projectId}.{ext}
// (no database column needed). Projects without a picture keep their category cover.
public class ProjectImageStore(IWebHostEnvironment environment)
{
    public const long MaxBytes = 2 * 1024 * 1024; // 2 MB

    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    private string Folder => Path.Combine(environment.WebRootPath, "uploads", "projects");

    // Returns an error text when the file is not a valid picture, otherwise null
    public static string? Validate(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            return "Upload a JPG, PNG or WebP picture.";
        }

        if (file.Length == 0 || file.Length > MaxBytes)
        {
            return "The picture must be smaller than 2 MB.";
        }

        if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
        {
            return "This file is not a picture.";
        }

        return null;
    }

    // URL of the project's picture (with a version so a new upload is shown at once), or null
    public string? GetUrl(int projectId)
    {
        var path = FindFile(projectId);
        if (path is null)
        {
            return null;
        }

        var version = File.GetLastWriteTimeUtc(path).Ticks;
        return $"/uploads/projects/{Path.GetFileName(path)}?v={version}";
    }

    public async Task SaveAsync(int projectId, IFormFile file)
    {
        Directory.CreateDirectory(Folder);
        Delete(projectId);

        // The file name is built from the project id, never from the uploaded name
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var path = Path.Combine(Folder, $"{projectId}{extension}");

        await using var stream = File.Create(path);
        await file.CopyToAsync(stream);
    }

    public void Delete(int projectId)
    {
        foreach (var extension in AllowedExtensions)
        {
            var path = Path.Combine(Folder, $"{projectId}{extension}");
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }

    private string? FindFile(int projectId) =>
        AllowedExtensions
            .Select(extension => Path.Combine(Folder, $"{projectId}{extension}"))
            .FirstOrDefault(File.Exists);
}
