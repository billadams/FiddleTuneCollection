using FiddleTuneCollection.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace FiddleTuneCollection.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SongCollectionController : ControllerBase
{
  [HttpGet]
  public JsonResult Get()
  {
    return new JsonResult(Song.GetSongs());
  }
}
