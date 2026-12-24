using FiddleTuneCollection.Server.Models.Interfaces;

namespace FiddleTuneCollection.Server.Models.Resources;

public class CoverArtFile : IFile
{
  public Guid FileName { get; set; }

  public CoverArtFile(Guid fileName)
  {
    FileName = fileName;
  }
}
