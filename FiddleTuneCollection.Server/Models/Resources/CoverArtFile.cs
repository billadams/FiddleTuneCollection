using FiddleTuneCollection.Server.Models.Interfaces;

namespace FiddleTuneCollection.Server.Models.Resources;

public class CoverArtFile : IFile
{
  public string FileName { get; set; }

  public CoverArtFile(string fileName)
  {
    FileName = fileName;
  }
}
