using Microsoft.AspNetCore.Mvc;

namespace FiddleTuneCollection.Server.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AudioController : ControllerBase
{
  private readonly string _fileStorageDirectory;

  public AudioController(IConfiguration configuration)
  {
    _fileStorageDirectory = configuration["FileStorage:Directory"] ?? throw new InvalidOperationException("File storage directory is not configured.");
  }

  [HttpGet("stream/{fileName}")]
  public async Task<IActionResult> StreamAudio(string fileName)
  {
    var filePath = Path.Combine(_fileStorageDirectory, "audio", "streaming", fileName);

    if (!System.IO.File.Exists(filePath))
    {
      return new JsonResult(new { error = "File not found" }) { StatusCode = 404 };
    }

    // EnableFileStreamResult or FileStream supports range requests (seeking)
    var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);

    return File(stream, "audio/mpeg", enableRangeProcessing: true);

    //return new JsonResult(new { audioFile = file });

    //var fileBytes = System.IO.File.ReadAllBytes(filePath);
    //var base64String = Convert.ToBase64String(fileBytes);
    //return new JsonResult(new { audioData = base64String });
  }
}
