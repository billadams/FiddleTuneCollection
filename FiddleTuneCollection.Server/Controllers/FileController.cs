using Microsoft.AspNetCore.Mvc;

namespace FiddleTuneCollection.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
  private readonly string _fileStorageDirectory;

  public FileController(IConfiguration configuration)
  {
    _fileStorageDirectory = configuration["FileStorage:Directory"] ?? throw new InvalidOperationException("File storage directory is not configured.");
  }

  [HttpGet("download/{fileName}")]
  public async Task<IActionResult> Download(string fileName)
  {
    var safeFileName = Path.GetFileName(fileName);
    var filePath = Path.Combine(_fileStorageDirectory, "downloads", "sheet_music", safeFileName);

    if (!System.IO.File.Exists(filePath))
    {
      return NotFound("The requested file was not found.");
    }

    // Look up metadata from DB.

    var contentType = "application/octet-stream";
    return PhysicalFile(filePath, contentType, safeFileName);
  }

  [HttpPost("upload")]
  [RequestSizeLimit(52_428_800)]
  public async Task<IActionResult> Upload(IFormFile file)
  {
    if (file == null || file.Length == 0)
    {
      return BadRequest("No file uploaded.");
    }

    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
    if (string.IsNullOrEmpty(ext))
    {
      return BadRequest("Invalid file type.");
    }

    Directory.CreateDirectory(_fileStorageDirectory);

    var safeFileName = $"{Guid.NewGuid()}{ext}";
    var filePath = Path.Combine(_fileStorageDirectory, "Uploads", safeFileName);

    await using var stream = new FileStream(filePath, FileMode.Create);
    await file.CopyToAsync(stream);

    // Save metadata to DB.
    // Assign a guid to each file as they're uploaded and store the guid in the DB along with the original file name and other metadata. Then, when a user requests to download a file, look up the guid in the DB to retrieve the original file name and other metadata.

    return Ok(new { FileName = safeFileName, OriginalName = file.FileName, Size = file.Length });
  }
}
