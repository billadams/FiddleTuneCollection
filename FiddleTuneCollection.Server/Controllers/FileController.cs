using Microsoft.AspNetCore.Mvc;

namespace FiddleTuneCollection.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FileController : ControllerBase
{
  private readonly string _fileStorageDirectory;

  public FileController(IWebHostEnvironment env, IConfiguration configuration)
  {
    _fileStorageDirectory = configuration["FileStorage:UploadDirectory"] ?? throw new InvalidOperationException("UploadDirectory is not configured.");
  }

  [HttpGet("download/{fileName}")]
  public async Task<IActionResult> DownloadPdf(string fileName)
  {
    var safeFileName = Path.GetFileName(fileName);
    var filePath = Path.Combine(_fileStorageDirectory, "Downloads", safeFileName);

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
    var filePath = Path.Combine(_fileStorageDirectory, safeFileName);

    await using var stream = new FileStream(filePath, FileMode.Create);
    await file.CopyToAsync(stream);

    // Save metadata to DB.

    return Ok(new { FileName = safeFileName, OriginalName = file.FileName, Size = file.Length });
  }
}
